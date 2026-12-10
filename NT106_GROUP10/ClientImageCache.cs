using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    public static class ClientImageCache
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        };

        // Tầng 1: RAM LRU Cache (giới hạn 100 ảnh để tránh tràn bộ nhớ)
        private const int MaxMemoryItems = 100;
        private static readonly object MemLock = new object();
        private static readonly Dictionary<string, LinkedListNode<CacheEntry>> MemMap =
            new Dictionary<string, LinkedListNode<CacheEntry>>(StringComparer.Ordinal);
        private static readonly LinkedList<CacheEntry> LruList = new LinkedList<CacheEntry>();

        // Gộp các request đang tải cùng 1 URL tại cùng thời điểm
        private static readonly ConcurrentDictionary<string, Task<byte[]>> InFlight =
            new ConcurrentDictionary<string, Task<byte[]>>(StringComparer.Ordinal);

        // Tầng 2: Disk Cache bền vững qua các lần tắt/mở app
        private static readonly string CacheDir = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NT106_GROUP10",
            "MediaCache"
        );
        private const long MaxDiskBytes = 250L * 1024 * 1024; // Giới hạn 250MB trên ổ đĩa

        private class CacheEntry
        {
            public string Key;
            public byte[] Data;
        }

        static ClientImageCache()
        {
            try
            {
                Directory.CreateDirectory(CacheDir);
                _ = Task.Run(() => PruneDiskCacheIfNeeded());
            }
            catch { }
        }

        public static async Task<Image> GetImageAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;

            byte[] bytes = await GetBytesAsync(url, ".img").ConfigureAwait(false);
            if (bytes == null || bytes.Length == 0) return null;

            return CreateDetachedBitmap(bytes);
        }

        public static async Task<string> GetOrDownloadFileAsync(string url, string defaultExt = ".mp4")
        {
            if (string.IsNullOrWhiteSpace(url)) return null;

            string diskPath = GetDiskFilePath(url, defaultExt);
            if (File.Exists(diskPath) && new FileInfo(diskPath).Length > 0)
            {
                try { File.SetLastAccessTimeUtc(diskPath, DateTime.UtcNow); } catch { }
                return diskPath;
            }

            byte[] bytes = await GetBytesAsync(url, defaultExt).ConfigureAwait(false);
            return (bytes != null && File.Exists(diskPath)) ? diskPath : null;
        }

        public static async Task<byte[]> GetBytesAsync(string url, string defaultExt = ".bin")
        {
            if (string.IsNullOrWhiteSpace(url)) return null;

            // 1. Kiểm tra RAM Cache
            byte[] cached = TryGetFromMemory(url);
            if (cached != null) return cached;

            // 2. Gộp request nếu URL này đang được tải dở
            Task<byte[]> task = InFlight.GetOrAdd(url, key => FetchWithDiskFallbackAsync(key, defaultExt));
            try
            {
                return await task.ConfigureAwait(false);
            }
            finally
            {
                InFlight.TryRemove(url, out _);
            }
        }

        public static void Invalidate(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return;

            lock (MemLock)
            {
                if (MemMap.TryGetValue(url, out LinkedListNode<CacheEntry> node))
                {
                    LruList.Remove(node);
                    MemMap.Remove(url);
                }
            }

            try
            {
                string prefix = ComputeHash(url);
                foreach (string file in Directory.GetFiles(CacheDir, prefix + ".*"))
                {
                    File.Delete(file);
                }
            }
            catch { }
        }

        private static async Task<byte[]> FetchWithDiskFallbackAsync(string url, string defaultExt)
        {
            string diskPath = GetDiskFilePath(url, defaultExt);

            // Kiểm tra Disk Cache trước khi tải từ Supabase
            try
            {
                if (File.Exists(diskPath))
                {
                    byte[] diskBytes = File.ReadAllBytes(diskPath);
                    if (diskBytes.Length > 0)
                    {
                        File.SetLastAccessTimeUtc(diskPath, DateTime.UtcNow);
                        PutToMemory(url, diskBytes);
                        return diskBytes;
                    }
                }
            }
            catch { }

            // Cache miss -> Tải từ mạng và ghi xuống Disk
            try
            {
                byte[] netBytes = await Http.GetByteArrayAsync(url).ConfigureAwait(false);
                if (netBytes == null || netBytes.Length == 0) return null;

                WriteFileAtomic(diskPath, netBytes);
                PutToMemory(url, netBytes);
                return netBytes;
            }
            catch
            {
                return null;
            }
        }

        private static string GetDiskFilePath(string url, string defaultExt)
        {
            string ext = defaultExt;
            try
            {
                string parsedExt = Path.GetExtension(new Uri(url).AbsolutePath);
                if (!string.IsNullOrWhiteSpace(parsedExt)) ext = parsedExt.ToLowerInvariant();
            }
            catch { }

            return Path.Combine(CacheDir, ComputeHash(url) + ext);
        }

        private static void WriteFileAtomic(string path, byte[] data)
        {
            try
            {
                Directory.CreateDirectory(CacheDir);
                string tmp = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllBytes(tmp, data);
                if (File.Exists(path)) File.Delete(path);
                File.Move(tmp, path);
            }
            catch { }
        }

        private static byte[] TryGetFromMemory(string key)
        {
            lock (MemLock)
            {
                if (MemMap.TryGetValue(key, out LinkedListNode<CacheEntry> node))
                {
                    LruList.Remove(node);
                    LruList.AddFirst(node);
                    return node.Value.Data;
                }
            }
            return null;
        }

        private static void PutToMemory(string key, byte[] data)
        {
            // Không lưu file quá lớn (> 8MB như video) vào RAM cache
            if (data.Length > 8 * 1024 * 1024) return;

            lock (MemLock)
            {
                if (MemMap.TryGetValue(key, out LinkedListNode<CacheEntry> existing))
                {
                    existing.Value.Data = data;
                    LruList.Remove(existing);
                    LruList.AddFirst(existing);
                    return;
                }

                if (MemMap.Count >= MaxMemoryItems && LruList.Last != null)
                {
                    LinkedListNode<CacheEntry> oldest = LruList.Last;
                    LruList.RemoveLast();
                    MemMap.Remove(oldest.Value.Key);
                }

                var node = new LinkedListNode<CacheEntry>(new CacheEntry { Key = key, Data = data });
                LruList.AddFirst(node);
                MemMap[key] = node;
            }
        }

        private static Bitmap CreateDetachedBitmap(byte[] bytes)
        {
            try
            {
                using (var ms = new MemoryStream(bytes))
                using (var temp = Image.FromStream(ms))
                {
                    return new Bitmap(temp);
                }
            }
            catch
            {
                return null;
            }
        }

        private static string ComputeHash(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                var sb = new StringBuilder(hash.Length * 2);
                foreach (byte b in hash) sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        private static void PruneDiskCacheIfNeeded()
        {
            try
            {
                var dir = new DirectoryInfo(CacheDir);
                if (!dir.Exists) return;

                var files = dir.GetFiles()
                    .OrderBy(f => f.LastAccessTimeUtc)
                    .ToList();

                long total = files.Sum(f => f.Length);
                foreach (FileInfo f in files)
                {
                    if (total <= MaxDiskBytes) break;
                    long len = f.Length;
                    f.Delete();
                    total -= len;
                }
            }
            catch { }
        }
    }
}
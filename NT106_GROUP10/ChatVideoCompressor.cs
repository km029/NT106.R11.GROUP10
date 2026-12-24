using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public static class ChatVideoCompressor
    {
        // Đường dẫn tải FFmpeg từ GitHub Releases khi máy chưa có file đi kèm hoặc cache
        private const string FfmpegDownloadUrl =
            "https://github.com/km029/NT106.R11.GROUP10/releases/download/tools-ffmpeg/ffmpeg.exe";

        // Ngưỡng kiểm tra tối thiểu (1 MB) để tránh lưu nhầm trang lỗi HTML khi tải thất bại
        private const long MinValidFfmpegBytes = 1024L * 1024L;

        // Khóa tránh tải trùng khi nhiều tác vụ nén video chạy cùng lúc
        private static readonly SemaphoreSlim _downloadLock = new SemaphoreSlim(1, 1);

        // Đường dẫn 1: thư mục con tools\ nằm ngay cạnh file chạy (vd: bin\Debug\tools\ffmpeg.exe hoặc bản đóng gói)
        private static string GetBundledFfmpegPath()
        {
            return Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "tools",
                "ffmpeg.exe");
        }

        // Đường dẫn 2 (khi chạy dev trong Visual Studio): từ bin\Debug\ hoặc bin\Release\ lùi lại 2 cấp về NT106_GROUP10\tools\ffmpeg.exe
        // Nếu đã đóng gói chạy độc lập (không thấy NT106_GROUP10.csproj ở thư mục lùi 2 cấp) thì trả về null
        private static string GetProjectToolsFfmpegPath()
        {
            string projectDir = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", ".."));

            if (!File.Exists(Path.Combine(projectDir, "NT106_GROUP10.csproj")))
                return null;

            return Path.Combine(projectDir, "tools", "ffmpeg.exe");
        }

        // Chọn nơi lưu khi gửi video lần đầu mà máy chưa có FFmpeg:
        // - Đang dev (chạy trong Visual Studio): lưu ở thư mục con tools\ của project (lùi 2 cấp từ bin\Debug hoặc bin\Release)
        //   để dùng chung 1 file duy nhất cho cả Debug và Release.
        // - Chạy bản đóng gói độc lập: lưu ngay trong thư mục con tools\ cạnh file chạy để dễ tìm và xóa gọn theo app.
        private static string GetDownloadTargetPath()
        {
            string projectToolsPath = GetProjectToolsFfmpegPath();
            if (!string.IsNullOrEmpty(projectToolsPath))
                return projectToolsPath;

            return GetBundledFfmpegPath();
        }

        private static bool IsValidBinary(string path)
        {
            return File.Exists(path) && new FileInfo(path).Length >= MinValidFfmpegBytes;
        }

        // Kiểm tra ffmpeg.exe có nằm trong biến môi trường PATH hệ thống hay không
        private static bool IsFfmpegInPath()
        {
            string pathEnv = Environment.GetEnvironmentVariable("PATH");
            if (string.IsNullOrEmpty(pathEnv))
                return false;

            foreach (string dir in pathEnv.Split(Path.PathSeparator))
            {
                try
                {
                    string trimmed = dir.Trim().Trim('"');
                    if (!string.IsNullOrEmpty(trimmed) && File.Exists(Path.Combine(trimmed, "ffmpeg.exe")))
                        return true;
                }
                catch { }
            }

            return false;
        }

        // Cơ chế tìm và tải FFmpeg (chỉ tải đúng 1 lần khi chưa có file):
        // - Khi gửi video lần đầu: kiểm tra thư mục con tools\ cạnh file chạy và thư mục tools\ của project (lùi 2 cấp khi dev).
        //   Nếu cả 2 nơi đều chưa có file hợp lệ thì hỏi người dùng rồi mới tải về đúng thư mục con tools\ đó.
        //   Trường hợp bị chặn không tải được (mất mạng, tường lửa, diệt virus, thiếu quyền ghi) sẽ trả về link để người dùng tự tải.
        // - Từ lần gửi video thứ 2, 3 trở đi: file đã tồn tại hợp lệ nên dùng ngay, không hỏi và không tải lại nữa.
        private static async Task<string> ResolveFfmpegPathAsync()
        {
            string bundledPath = GetBundledFfmpegPath();
            if (IsValidBinary(bundledPath))
                return bundledPath;

            string projectToolsPath = GetProjectToolsFfmpegPath();
            if (!string.IsNullOrEmpty(projectToolsPath) && IsValidBinary(projectToolsPath))
                return projectToolsPath;

            // Giữ ngữ cảnh UI thread để hộp thoại xác nhận hiển thị đúng trên màn hình
            await _downloadLock.WaitAsync();
            try
            {
                // Kiểm tra lại sau khi vào khóa phòng trường hợp tác vụ gửi video khác vừa tải xong
                if (IsValidBinary(bundledPath))
                    return bundledPath;

                if (!string.IsNullOrEmpty(projectToolsPath) && IsValidBinary(projectToolsPath))
                    return projectToolsPath;

                string targetPath = GetDownloadTargetPath();

                DialogResult confirm = MessageBox.Show(
                    "Đây là lần gửi video đầu tiên và máy chưa có công cụ FFmpeg (~105 MB).\n" +
                    "FFmpeg dùng để nén video trước khi truyền qua mạng (giảm dung lượng, gửi ổn định hơn).\n\n" +
                    $"Nguồn tải (GitHub Releases của nhóm):\n{FfmpegDownloadUrl}\n\n" +
                    $"Nơi lưu (từ các lần gửi sau sẽ dùng lại, không cần tải nữa):\n{targetPath}\n\n" +
                    "Bạn có đồng ý tải về ngay không?",
                    "Xác nhận tải FFmpeg",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                {
                    throw new OperationCanceledException(
                        "Bạn đã hủy tải FFmpeg. Để gửi video, ứng dụng cần FFmpeg nhằm nén video trước khi truyền qua mạng.\n\n" +
                        $"Bạn có thể tự tải trực tiếp tại:\n{FfmpegDownloadUrl}\n\n" +
                        $"Sau đó chép file ffmpeg.exe vào đường dẫn:\n{targetPath}\n\n" +
                        "(Từ các lần gửi video sau khi có file sẽ không cần tải lại nữa.)");
                }

                // Tải ra file tạm .part rồi mới đổi tên để tránh để lại file lỗi nếu mất mạng giữa chừng
                string tempPath = targetPath + ".part";
                try
                {
                    string folder = Path.GetDirectoryName(targetPath);
                    if (!string.IsNullOrEmpty(folder))
                        Directory.CreateDirectory(folder);

                    if (File.Exists(tempPath))
                        File.Delete(tempPath);

                    ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                    using (var client = new WebClient())
                    {
                        client.Headers[HttpRequestHeader.UserAgent] = "NT106_GROUP10";
                        await client.DownloadFileTaskAsync(new Uri(FfmpegDownloadUrl), tempPath).ConfigureAwait(false);
                    }

                    if (!IsValidBinary(tempPath))
                        throw new InvalidOperationException("File FFmpeg tải về không hợp lệ hoặc bị thiếu dung lượng.");

                    if (File.Exists(targetPath))
                        File.Delete(targetPath);

                    File.Move(tempPath, targetPath);
                    return targetPath;
                }
                catch (Exception ex)
                {
                    try
                    {
                        if (File.Exists(tempPath))
                            File.Delete(tempPath);
                    }
                    catch { }

                    // Fallback sang ffmpeg cài trong PATH hệ thống nếu không có file đi kèm
                    if (IsFfmpegInPath())
                        return "ffmpeg";

                    // Nếu bị chặn tải hoặc lỗi ghi file, gửi kèm link và thư mục đích để người dùng tự tải thủ công
                    throw new InvalidOperationException(
                        "Không thể tự tải FFmpeg (có thể do mất mạng, tường lửa/diệt virus chặn hoặc không có quyền ghi thư mục).\n" +
                        "FFmpeg là công cụ nén video trước khi truyền qua mạng để giảm dung lượng và gửi video ổn định hơn.\n\n" +
                        $"Bạn có thể tự tải trực tiếp tại:\n{FfmpegDownloadUrl}\n\n" +
                        $"Sau đó chép file ffmpeg.exe vào đúng đường dẫn sau:\n{targetPath}\n\n" +
                        "(Gửi lại video sau khi chép xong — từ các lần sau sẽ không cần tải lại.)\n\n" +
                        $"Chi tiết lỗi: {ex.Message}", ex);
                }
            }
            finally
            {
                _downloadLock.Release();
            }
        }

        /// <summary>
        /// Nén video bất đồng bộ về MP4 (720p, H.264 + AAC, CRF 28) và trả về đường dẫn file tạm.
        /// </summary>
        public static async Task<string> CompressToTempMp4Async(string inputPath)
        {
            if (string.IsNullOrWhiteSpace(inputPath) || !File.Exists(inputPath))
                throw new FileNotFoundException("Không tìm thấy file video.", inputPath);

            string ffmpegPath = await ResolveFfmpegPathAsync().ConfigureAwait(false);
            string tempOutput = Path.Combine(
                Path.GetTempPath(),
                $"chat_vid_{Guid.NewGuid():N}.mp4");

            // Giới hạn tối đa 720p (giữ tỉ lệ, đảm bảo cạnh chẵn cho H.264), nén H.264 CRF 28 + AAC 96k
            string arguments =
                $"-y -i \"{inputPath}\" " +
                "-vf \"scale='min(1280,iw)':'min(720,ih)':force_original_aspect_ratio=decrease,scale=trunc(iw/2)*2:trunc(ih/2)*2\" " +
                "-c:v libx264 -preset veryfast -crf 28 -pix_fmt yuv420p " +
                "-c:a aac -b:a 96k -movflags +faststart " +
                $"\"{tempOutput}\"";

            var errorBuilder = new StringBuilder();

            var startInfo = new ProcessStartInfo
            {
                FileName = ffmpegPath,
                Arguments = arguments,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardError = true,
                RedirectStandardOutput = true
            };

            await Task.Run(() =>
            {
                using (var process = new Process { StartInfo = startInfo })
                {
                    process.ErrorDataReceived += (s, e) =>
                    {
                        if (!string.IsNullOrEmpty(e.Data))
                            errorBuilder.AppendLine(e.Data);
                    };

                    try
                    {
                        process.Start();
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException(
                            $"Không thể khởi chạy FFmpeg ({ffmpegPath}). Hãy kiểm tra thư mục tools\\ffmpeg.exe.", ex);
                    }

                    process.BeginErrorReadLine();
                    process.WaitForExit();

                    if (process.ExitCode != 0 || !File.Exists(tempOutput))
                    {
                        throw new InvalidOperationException(
                            $"Nén video thất bại (mã lỗi {process.ExitCode}):\n{errorBuilder}");
                    }
                }
            });

            return tempOutput;
        }
    }
}

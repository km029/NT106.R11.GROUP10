using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace NT106_GROUP10
{
    public class ReelItem
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorUsername { get; set; }
        public string AuthorAvatar { get; set; }
        public string VideoUrl { get; set; }
        public string Caption { get; set; }
        public string Privacy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int LikeCount { get; set; }
        public bool IsLiked { get; set; }
    }

    public class ReelLikeResult
    {
        public bool IsLiked { get; set; }
        public int LikeCount { get; set; }
    }

    public static class SupabaseReelsService
    {
        private const string DefaultAvatarUrl =
            "https://lsrfjfimhjyvxcswdvai.supabase.co/storage/v1/object/public/avatars/Avatar_Default_145px.png";

        private static string BaseUrl => SupabaseConfig.ProjectUrl.TrimEnd('/');
        private static string ApiKey => SupabaseConfig.PublishableKey;

        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        private static readonly HttpClient UploadHttp = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(3)
        };

        public static string GetCurrentUserId()
        {
            return (SupabaseAuthService.CurrentUserId ?? UserSession.UserId ?? "").Trim();
        }

        public static bool IsOwnedByCurrentUser(ReelItem item)
        {
            string currentUserId = GetCurrentUserId();
            return item != null
                && !string.IsNullOrEmpty(currentUserId)
                && string.Equals(item.UserId, currentUserId, StringComparison.OrdinalIgnoreCase);
        }

        private static HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            var req = new HttpRequestMessage(method, url);
            req.Headers.Add("apikey", ApiKey);
            if (!string.IsNullOrEmpty(SupabaseAuthService.AccessToken))
                req.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SupabaseAuthService.AccessToken);
            return req;
        }

        // 1. Lấy danh sách Reels để phát trên ReelsControl
        public static async Task<List<ReelItem>> GetReelsAsync(int limit = 50)
        {
            string currentUserId = GetCurrentUserId();
            string url = $"{BaseUrl}/rest/v1/reels?select=id,user_id,video_url,caption,privacy,created_at,profiles(username,display_name,avatar_url),reel_likes(user_id)&order=created_at.desc&limit={limit}";

            using (var req = CreateRequest(HttpMethod.Get, url))
            using (var res = await Http.SendAsync(req).ConfigureAwait(false))
            {
                string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!res.IsSuccessStatusCode)
                    throw new Exception("Lỗi tải danh sách Reels: " + body);

                JArray arr = JArray.Parse(body);
                var result = new List<ReelItem>();

                foreach (JObject obj in arr)
                {
                    ReelItem item = ParseReelObject(obj, currentUserId);
                    if (item != null) result.Add(item);
                }

                return result;
            }
        }

        // 2. Lấy danh sách video đã thả tim của user hiện tại
        public static async Task<List<ReelItem>> GetLikedReelsAsync()
        {
            string currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId))
                return new List<ReelItem>();

            string url = $"{BaseUrl}/rest/v1/reel_likes?user_id=eq.{currentUserId}&select=created_at,reels(id,user_id,video_url,caption,privacy,created_at,profiles(username,display_name,avatar_url),reel_likes(user_id))";

            using (var req = CreateRequest(HttpMethod.Get, url))
            using (var res = await Http.SendAsync(req).ConfigureAwait(false))
            {
                string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!res.IsSuccessStatusCode)
                    throw new Exception("Lỗi tải danh sách video đã tim: " + body);

                JArray arr = JArray.Parse(body);
                var parsed = new List<(DateTime LikedAt, ReelItem Reel)>();

                foreach (JObject row in arr)
                {
                    JObject reelObj = row["reels"] as JObject;
                    ReelItem item = ParseReelObject(reelObj, currentUserId);
                    if (item != null)
                    {
                        item.IsLiked = true;
                        DateTime likedAt = row["created_at"]?.Value<DateTime>() ?? item.CreatedAt;
                        parsed.Add((likedAt, item));
                    }
                }

                return parsed.OrderByDescending(x => x.LikedAt)
                             .Select(x => x.Reel)
                             .ToList();
            }
        }

        // 3. Thả tim / Bỏ tim 1 video
        public static async Task<ReelLikeResult> ToggleLikeAsync(string reelId)
        {
            string url = $"{BaseUrl}/rest/v1/rpc/toggle_reel_like";
            var payload = new { p_reel_id = reelId };

            using (var req = CreateRequest(HttpMethod.Post, url))
            {
                req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                using (var res = await Http.SendAsync(req).ConfigureAwait(false))
                {
                    string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!res.IsSuccessStatusCode)
                        throw new Exception("Lỗi thả tim: " + body);

                    JArray arr = JArray.Parse(body);
                    if (arr.Count == 0) return null;

                    return new ReelLikeResult
                    {
                        IsLiked = arr[0]["is_liked"]?.Value<bool>() ?? false,
                        LikeCount = arr[0]["like_count"]?.Value<int>() ?? 0
                    };
                }
            }
        }

        // 4. Upload video MP4 lên Storage và tạo dòng mới trong public.reels
        public static async Task<ReelItem> CreateReelAsync(string localFilePath, string caption, string privacy = "public")
        {
            string currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId))
                throw new Exception("Bạn cần đăng nhập để đăng video.");

            if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
                throw new Exception("Không tìm thấy file video đã chọn.");

            string objectPath = $"{currentUserId}/{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}_{Guid.NewGuid():N}.mp4";
            string uploadUrl = $"{BaseUrl}/storage/v1/object/reels/{objectPath}";

            byte[] fileBytes = File.ReadAllBytes(localFilePath);
            using (var req = CreateRequest(HttpMethod.Post, uploadUrl))
            {
                req.Headers.Add("x-upsert", "true");
                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue("video/mp4");
                req.Content = content;

                using (var res = await UploadHttp.SendAsync(req).ConfigureAwait(false))
                {
                    string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!res.IsSuccessStatusCode)
                        throw new Exception("Lỗi upload video lên Storage: " + body);
                }
            }

            string publicVideoUrl = $"{BaseUrl}/storage/v1/object/public/reels/{objectPath}";
            string insertUrl = $"{BaseUrl}/rest/v1/reels?select=id,user_id,video_url,caption,privacy,created_at,profiles(username,display_name,avatar_url),reel_likes(user_id)";
            var payload = new
            {
                user_id = currentUserId,
                video_url = publicVideoUrl,
                caption = caption ?? "",
                privacy = string.IsNullOrWhiteSpace(privacy) ? "public" : privacy
            };

            using (var req = CreateRequest(HttpMethod.Post, insertUrl))
            {
                req.Headers.Add("Prefer", "return=representation");
                req.Content = new StringContent(JsonConvert.SerializeObject(payload), Encoding.UTF8, "application/json");

                using (var res = await Http.SendAsync(req).ConfigureAwait(false))
                {
                    string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                    if (!res.IsSuccessStatusCode)
                        throw new Exception("Lỗi lưu thông tin video: " + body);

                    JArray arr = JArray.Parse(body);
                    if (arr.Count == 0) return null;
                    return ParseReelObject(arr[0] as JObject, currentUserId);
                }
            }
        }

        // 5. Xóa video của chính mình (xóa DB và xóa luôn file trên Storage nếu có)
        public static async Task DeleteReelAsync(string reelId, string videoUrl = null)
        {
            string currentUserId = GetCurrentUserId();
            if (string.IsNullOrEmpty(currentUserId) || string.IsNullOrWhiteSpace(reelId))
                throw new Exception("Thiếu thông tin để xóa video.");

            string deleteUrl = $"{BaseUrl}/rest/v1/reels?id=eq.{reelId}&user_id=eq.{currentUserId}";
            using (var req = CreateRequest(HttpMethod.Delete, deleteUrl))
            using (var res = await Http.SendAsync(req).ConfigureAwait(false))
            {
                string body = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!res.IsSuccessStatusCode)
                    throw new Exception("Lỗi xóa video: " + body);
            }

            string publicPrefix = $"{BaseUrl}/storage/v1/object/public/reels/";
            if (!string.IsNullOrWhiteSpace(videoUrl) &&
                videoUrl.StartsWith(publicPrefix, StringComparison.OrdinalIgnoreCase))
            {
                string objectPath = videoUrl.Substring(publicPrefix.Length);
                string storageDeleteUrl = $"{BaseUrl}/storage/v1/object/reels/{objectPath}";
                try
                {
                    using (var req = CreateRequest(HttpMethod.Delete, storageDeleteUrl))
                    using (var res = await Http.SendAsync(req).ConfigureAwait(false))
                    {
                        // Bỏ qua lỗi Storage nếu file không tồn tại
                    }
                }
                catch { }
            }
        }

        private static ReelItem ParseReelObject(JObject obj, string currentUserId)
        {
            if (obj == null) return null;

            JObject profile = obj["profiles"] as JObject;
            JArray likes = obj["reel_likes"] as JArray ?? new JArray();

            string username = (string)profile?["username"] ?? "nguoidung";
            string displayName = (string)profile?["display_name"];
            if (string.IsNullOrWhiteSpace(displayName))
                displayName = username;

            string avatarUrl = (string)profile?["avatar_url"];
            if (string.IsNullOrWhiteSpace(avatarUrl))
                avatarUrl = DefaultAvatarUrl;

            bool isLiked = !string.IsNullOrEmpty(currentUserId) &&
                           likes.Any(x => string.Equals((string)x["user_id"], currentUserId, StringComparison.OrdinalIgnoreCase));

            return new ReelItem
            {
                Id = (string)obj["id"],
                UserId = (string)obj["user_id"],
                AuthorName = displayName,
                AuthorUsername = username,
                AuthorAvatar = avatarUrl,
                VideoUrl = (string)obj["video_url"],
                Caption = (string)obj["caption"] ?? "",
                Privacy = (string)obj["privacy"] ?? "public",
                CreatedAt = obj["created_at"]?.Value<DateTime>() ?? DateTime.UtcNow,
                LikeCount = likes.Count,
                IsLiked = isLiked
            };
        }
    }
}
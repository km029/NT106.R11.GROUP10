using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    public class SupabaseHomeService
    {
        public const int MaxStoryVideoSeconds = 15;
        private static readonly HttpClient Http = new HttpClient();

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder buffer, int bufferSize, IntPtr hwndCallback);

        public static string GetCurrentUserId()
        {
            string token = SupabaseAuthService.AccessToken;
            if (string.IsNullOrWhiteSpace(token)) return "";

            try
            {
                string[] parts = token.Split('.');
                if (parts.Length < 2) return "";

                string payload = parts[1].Replace('-', '+').Replace('_', '/');
                switch (payload.Length % 4)
                {
                    case 2: payload += "=="; break;
                    case 3: payload += "="; break;
                }

                byte[] bytes = Convert.FromBase64String(payload);
                string json = Encoding.UTF8.GetString(bytes);
                using (JsonDocument doc = JsonDocument.Parse(json))
                {
                    if (doc.RootElement.TryGetProperty("sub", out JsonElement sub))
                        return sub.GetString() ?? "";
                }
            }
            catch { }

            return "";
        }

        public static string FormatRelativeTime(DateTime createdAt)
        {
            if (createdAt == DateTime.MinValue) return "Vừa xong";
            DateTime local = createdAt.Kind == DateTimeKind.Utc ? createdAt.ToLocalTime() : createdAt;
            TimeSpan diff = DateTime.Now - local;

            if (diff.TotalSeconds < 60) return "Vừa xong";
            if (diff.TotalMinutes < 60) return $"{(int)diff.TotalMinutes} phút trước";
            if (diff.TotalHours < 24) return $"{(int)diff.TotalHours} giờ trước";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} ngày trước";
            return local.ToString("dd/MM/yyyy HH:mm");
        }

        public static string FormatPrivacyBadge(string privacy)
        {
            switch ((privacy ?? "public").ToLowerInvariant())
            {
                case "friends": return "👥 Bạn bè";
                case "private": return "🔒 Chỉ mình tôi";
                default: return "🌐 Công khai";
            }
        }

        public static async Task<Image> LoadImageFromUrlAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            try
            {
                byte[] bytes = await Http.GetByteArrayAsync(url);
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

        public static async Task<string> DownloadVideoToTempAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            try
            {
                string ext = ".mp4";
                try
                {
                    string path = new Uri(url).AbsolutePath;
                    string parsedExt = Path.GetExtension(path);
                    if (!string.IsNullOrWhiteSpace(parsedExt)) ext = parsedExt;
                }
                catch { }

                string tempFile = Path.Combine(Path.GetTempPath(), "story_" + Guid.NewGuid().ToString("N") + ext);
                byte[] bytes = await Http.GetByteArrayAsync(url);
                File.WriteAllBytes(tempFile, bytes);
                return tempFile;
            }
            catch
            {
                return null;
            }
        }

        public static int GetVideoDurationSeconds(string filePath)
        {
            string alias = "vid_" + Guid.NewGuid().ToString("N");
            try
            {
                mciSendString($"open \"{filePath}\" type mpegvideo alias {alias}", null, 0, IntPtr.Zero);
                mciSendString($"set {alias} time format milliseconds", null, 0, IntPtr.Zero);

                var sb = new StringBuilder(64);
                mciSendString($"status {alias} length", sb, sb.Capacity, IntPtr.Zero);

                if (long.TryParse(sb.ToString().Trim(), out long ms))
                    return (int)Math.Ceiling(ms / 1000.0);
            }
            catch { }
            finally
            {
                mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            }
            return 0;
        }

        public static async Task<string> UploadMediaAsync(string localFilePath, string folder)
        {
            string ext = Path.GetExtension(localFilePath).ToLowerInvariant();
            string userId = GetCurrentUserId();
            string objectPath = $"{folder}/{userId}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
            string uploadUrl = $"{SupabaseConfig.ProjectUrl.TrimEnd('/')}/storage/v1/object/social-media/{objectPath}";

            string contentType = "application/octet-stream";
            if (ext == ".jpg" || ext == ".jpeg") contentType = "image/jpeg";
            else if (ext == ".png") contentType = "image/png";
            else if (ext == ".webp") contentType = "image/webp";
            else if (ext == ".mp4") contentType = "video/mp4";
            else if (ext == ".wmv") contentType = "video/x-ms-wmv";
            else if (ext == ".mov") contentType = "video/quicktime";

            byte[] fileBytes = File.ReadAllBytes(localFilePath);

            using (var request = new HttpRequestMessage(HttpMethod.Post, uploadUrl))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Headers.Add("x-upsert", "true");

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                request.Content = content;

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi upload file lên Storage: " + err);
                    }
                }
            }

            return $"{SupabaseConfig.ProjectUrl.TrimEnd('/')}/storage/v1/object/public/social-media/{objectPath}";
        }

        // ================= STORIES =================

        public static async Task<List<StoryItem>> GetStoriesAsync()
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_active_stories";
            var list = new List<StoryItem>();

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi tải Story: " + body);

                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        foreach (JsonElement el in doc.RootElement.EnumerateArray())
                        {
                            list.Add(new StoryItem
                            {
                                Id = GetString(el, "id"),
                                UserId = GetString(el, "user_id"),
                                AuthorName = GetString(el, "author_name"),
                                AuthorAvatar = GetString(el, "author_avatar"),
                                MediaUrl = GetString(el, "media_url"),
                                MediaType = string.IsNullOrWhiteSpace(GetString(el, "media_type")) ? "image" : GetString(el, "media_type"),
                                DurationSeconds = GetInt(el, "duration_seconds", 5),
                                CreatedAt = GetDateTime(el, "created_at")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static async Task CreateStoryAsync(string mediaUrl, string mediaType, int durationSeconds)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/stories";
            string userId = GetCurrentUserId();
            string json = "{"
                        + "\"user_id\":\"" + EscapeJson(userId) + "\","
                        + "\"media_url\":\"" + EscapeJson(mediaUrl) + "\","
                        + "\"media_type\":\"" + EscapeJson(mediaType) + "\","
                        + "\"duration_seconds\":" + durationSeconds
                        + "}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi đăng Story: " + err);
                    }
                }
            }
        }

        public static async Task DeleteStoryAsync(string storyId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/stories?id=eq." + storyId;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi xóa Story: " + err);
                    }
                }
            }
        }

        // ================= POSTS (FEED) =================

        public static async Task<List<PostItem>> GetFeedAsync()
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_home_feed";
            var list = new List<PostItem>();

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi tải bảng tin: " + body);

                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        foreach (JsonElement el in doc.RootElement.EnumerateArray())
                        {
                            string privacy = GetString(el, "privacy");
                            list.Add(new PostItem
                            {
                                Id = GetString(el, "id"),
                                UserId = GetString(el, "user_id"),
                                AuthorName = GetString(el, "author_name"),
                                AuthorAvatar = GetString(el, "author_avatar"),
                                Caption = GetString(el, "caption"),
                                ImageUrl = GetString(el, "image_url"),
                                Privacy = string.IsNullOrWhiteSpace(privacy) ? "public" : privacy,
                                CreatedAt = GetDateTime(el, "created_at"),
                                LikeCount = GetInt(el, "like_count", 0),
                                CommentCount = GetInt(el, "comment_count", 0),
                                IsLiked = GetBool(el, "is_liked")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static async Task CreatePostAsync(string caption, string imageUrl, string privacy = "public")
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/posts";
            string userId = GetCurrentUserId();
            string imgPart = string.IsNullOrEmpty(imageUrl) ? "null" : "\"" + EscapeJson(imageUrl) + "\"";
            string json = "{"
                        + "\"user_id\":\"" + EscapeJson(userId) + "\","
                        + "\"caption\":\"" + EscapeJson(caption ?? "") + "\","
                        + "\"image_url\":" + imgPart + ","
                        + "\"privacy\":\"" + EscapeJson(privacy ?? "public") + "\""
                        + "}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi đăng bài: " + err);
                    }
                }
            }
        }

        public static async Task UpdatePostAsync(string postId, string newCaption)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/posts?id=eq." + postId;
            string json = "{\"caption\":\"" + EscapeJson(newCaption ?? "") + "\"}";

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi cập nhật bài viết: " + err);
                    }
                }
            }
        }

        public static async Task UpdatePostFullAsync(string postId, string newCaption, string newImageUrl, string newPrivacy)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/posts?id=eq." + postId;
            string imgPart = string.IsNullOrEmpty(newImageUrl) ? "null" : "\"" + EscapeJson(newImageUrl) + "\"";
            string json = "{"
                        + "\"caption\":\"" + EscapeJson(newCaption ?? "") + "\","
                        + "\"image_url\":" + imgPart + ","
                        + "\"privacy\":\"" + EscapeJson(newPrivacy ?? "public") + "\""
                        + "}";

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi cập nhật bài viết: " + err);
                    }
                }
            }
        }

        public static async Task DeletePostAsync(string postId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/posts?id=eq." + postId;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi xóa bài viết: " + err);
                    }
                }
            }
        }

        // ================= LIKES =================

        public static async Task<ToggleLikeResult> ToggleLikeAsync(string postId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/toggle_post_like";
            string json = "{\"p_post_id\":\"" + EscapeJson(postId) + "\"}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi thả thích: " + body);

                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        JsonElement el = doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0
                            ? doc.RootElement[0]
                            : doc.RootElement;

                        return new ToggleLikeResult
                        {
                            IsLiked = GetBool(el, "is_liked"),
                            LikeCount = GetInt(el, "like_count", 0)
                        };
                    }
                }
            }
        }

        public static async Task<List<string>> GetPostLikesAsync(string postId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_post_likes";
            string json = "{\"p_post_id\":\"" + EscapeJson(postId) + "\"}";
            var names = new List<string>();

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi tải danh sách lượt thích: " + body);

                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        foreach (JsonElement el in doc.RootElement.EnumerateArray())
                        {
                            string name = GetString(el, "display_name");
                            if (!string.IsNullOrWhiteSpace(name)) names.Add(name);
                        }
                    }
                }
            }
            return names;
        }

        // ================= COMMENTS =================

        public static async Task<List<CommentItem>> GetCommentsAsync(string postId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_post_comments";
            string json = "{\"p_post_id\":\"" + EscapeJson(postId) + "\"}";
            var list = new List<CommentItem>();

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi tải bình luận: " + body);

                    using (JsonDocument doc = JsonDocument.Parse(body))
                    {
                        foreach (JsonElement el in doc.RootElement.EnumerateArray())
                        {
                            string authorName = GetString(el, "author_name");
                            if (string.IsNullOrWhiteSpace(authorName))
                                authorName = GetString(el, "display_name");

                            string authorAvatar = GetString(el, "author_avatar");
                            if (string.IsNullOrWhiteSpace(authorAvatar))
                                authorAvatar = GetString(el, "avatar_url");

                            list.Add(new CommentItem
                            {
                                Id = GetString(el, "id"),
                                UserId = GetString(el, "user_id"),
                                AuthorName = string.IsNullOrWhiteSpace(authorName) ? "Người dùng" : authorName,
                                AuthorAvatar = authorAvatar,
                                Content = GetString(el, "content"),
                                CreatedAt = GetDateTime(el, "created_at")
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static async Task AddCommentAsync(string postId, string content)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/post_comments";
            string userId = GetCurrentUserId();
            string json = "{"
                        + "\"post_id\":\"" + EscapeJson(postId) + "\","
                        + "\"user_id\":\"" + EscapeJson(userId) + "\","
                        + "\"content\":\"" + EscapeJson(content.Trim()) + "\""
                        + "}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi gửi bình luận: " + err);
                    }
                }
            }
        }

        public static async Task UpdateCommentAsync(string commentId, string newContent)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/post_comments?id=eq." + commentId;
            string json = "{\"content\":\"" + EscapeJson(newContent.Trim()) + "\"}";

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi sửa bình luận: " + err);
                    }
                }
            }
        }

        public static async Task DeleteCommentAsync(string commentId)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/post_comments?id=eq." + commentId;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi xóa bình luận: " + err);
                    }
                }
            }
        }

        // ================= JSON HELPERS =================

        private static string GetString(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String)
                return val.GetString() ?? "";
            return "";
        }

        private static int GetInt(JsonElement el, string prop, int fallback)
        {
            if (el.TryGetProperty(prop, out JsonElement val))
            {
                if (val.ValueKind == JsonValueKind.Number && val.TryGetInt32(out int num))
                    return num;
                if (val.ValueKind == JsonValueKind.String && int.TryParse(val.GetString(), out int parsed))
                    return parsed;
            }
            return fallback;
        }

        private static bool GetBool(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out JsonElement val))
            {
                if (val.ValueKind == JsonValueKind.True) return true;
                if (val.ValueKind == JsonValueKind.False) return false;
            }
            return false;
        }

        private static DateTime GetDateTime(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String)
            {
                if (DateTime.TryParse(val.GetString(), out DateTime dt))
                    return dt;
            }
            return DateTime.MinValue;
        }

        private static string EscapeJson(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            return s.Replace("\\", "\\\\")
                    .Replace("\"", "\\\"")
                    .Replace("\r", "\\r")
                    .Replace("\n", "\\n")
                    .Replace("\t", "\\t");
        }
    }

    public class PostItem
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorAvatar { get; set; }
        public string Caption { get; set; }
        public string ImageUrl { get; set; }
        public string Privacy { get; set; }
        public DateTime CreatedAt { get; set; }
        public int LikeCount { get; set; }
        public int CommentCount { get; set; }
        public bool IsLiked { get; set; }
    }

    public class StoryItem
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorAvatar { get; set; }
        public string MediaUrl { get; set; }
        public string MediaType { get; set; }
        public int DurationSeconds { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CommentItem
    {
        public string Id { get; set; }
        public string UserId { get; set; }
        public string AuthorName { get; set; }
        public string AuthorAvatar { get; set; }
        public string Content { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ToggleLikeResult
    {
        public bool IsLiked { get; set; }
        public int LikeCount { get; set; }
    }
}
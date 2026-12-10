using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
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
        private static readonly HttpClient Http = new HttpClient { Timeout = TimeSpan.FromSeconds(25) };

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, StringBuilder buffer, int bufferSize, IntPtr hwndCallback);

        // Giải mã JWT payload lấy user id ("sub")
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

                string json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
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

        public static Task<Image> LoadImageFromUrlAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return Task.FromResult<Image>(null);

            string lower = url.Split('?')[0].ToLowerInvariant();
            if (lower.EndsWith(".mp4") || lower.EndsWith(".wmv") || lower.EndsWith(".mov") || lower.EndsWith(".webm"))
                return Task.FromResult<Image>(null);

            return ClientImageCache.GetImageAsync(url);
        }

        public static Task<string> DownloadVideoToTempAsync(string url)
        {
            return ClientImageCache.GetOrDownloadFileAsync(url, ".mp4");
        }

        // Đo thời lượng video cục bộ thông qua Win32 MCI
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
            byte[] fileBytes;
            string contentType = "application/octet-stream";

            // Nén & resize ảnh trước khi upload để tiết kiệm Storage Egress
            if (ext == ".jpg" || ext == ".jpeg" || ext == ".png" || ext == ".bmp")
            {
                int maxWidth = string.Equals(folder, "avatars", StringComparison.OrdinalIgnoreCase) ? 256 : 1280;
                if (TryCompressImageToJpeg(localFilePath, maxWidth, 82L, out byte[] compressed))
                {
                    fileBytes = compressed;
                    ext = ".jpg";
                    contentType = "image/jpeg";
                }
                else
                {
                    fileBytes = File.ReadAllBytes(localFilePath);
                    contentType = ext == ".png" ? "image/png" : "image/jpeg";
                }
            }
            else
            {
                fileBytes = File.ReadAllBytes(localFilePath);
                if (ext == ".webp") contentType = "image/webp";
                else if (ext == ".mp4") contentType = "video/mp4";
                else if (ext == ".wmv") contentType = "video/x-ms-wmv";
                else if (ext == ".mov") contentType = "video/quicktime";
            }

            string objectPath = $"{folder}/{GetCurrentUserId()}_{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{ext}";
            string baseUrl = SupabaseConfig.ProjectUrl.TrimEnd('/');
            string uploadUrl = $"{baseUrl}/storage/v1/object/social-media/{objectPath}";

            using (var request = new HttpRequestMessage(HttpMethod.Post, uploadUrl))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                request.Content = content;

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi upload file lên Storage: " + await response.Content.ReadAsStringAsync());
                }
            }

            return $"{baseUrl}/storage/v1/object/public/social-media/{objectPath}";
        }

        private static bool TryCompressImageToJpeg(string filePath, int maxWidth, long quality, out byte[] jpegBytes)
        {
            jpegBytes = null;
            try
            {
                using (var src = Image.FromFile(filePath))
                {
                    // Giữ đúng hướng xoay EXIF của ảnh chụp từ điện thoại
                    if (src.PropertyIdList.Contains(0x0112))
                    {
                        PropertyItem prop = src.GetPropertyItem(0x0112);
                        int orientation = BitConverter.ToUInt16(prop.Value, 0);
                        if (orientation == 3) src.RotateFlip(RotateFlipType.Rotate180FlipNone);
                        else if (orientation == 6) src.RotateFlip(RotateFlipType.Rotate90FlipNone);
                        else if (orientation == 8) src.RotateFlip(RotateFlipType.Rotate270FlipNone);
                    }

                    int newW = src.Width;
                    int newH = src.Height;
                    if (src.Width > maxWidth)
                    {
                        newW = maxWidth;
                        newH = (int)Math.Round(src.Height * ((double)maxWidth / src.Width));
                    }

                    using (var bmp = new Bitmap(newW, newH))
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White); // Nền trắng nếu chuyển từ PNG trong suốt sang JPEG
                        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        g.DrawImage(src, 0, 0, newW, newH);

                        ImageCodecInfo codec = ImageCodecInfo.GetImageEncoders()
                            .First(c => c.FormatID == ImageFormat.Jpeg.Guid);
                        using (var encParams = new EncoderParameters(1))
                        {
                            encParams.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, quality);
                            using (var ms = new MemoryStream())
                            {
                                bmp.Save(ms, codec, encParams);
                                jpegBytes = ms.ToArray();
                                return true;
                            }
                        }
                    }
                }
            }
            catch
            {
                return false;
            }
        }

        private static async Task<string> SendRequestAsync(HttpMethod method, string relativePath, string jsonBody, string errorPrefix)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + relativePath;
            using (var request = new HttpRequestMessage(method, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                if (jsonBody != null)
                    request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception($"{errorPrefix} ({(int)response.StatusCode}): {body}");
                    return body;
                }
            }
        }

        // ================= STORIES =================

        public static async Task<List<StoryItem>> GetStoriesAsync()
        {
            string body = await SendRequestAsync(HttpMethod.Post, "/rest/v1/rpc/get_active_stories", "{}", "Lỗi tải Story");
            var list = new List<StoryItem>();

            using (JsonDocument doc = JsonDocument.Parse(body))
            {
                foreach (JsonElement el in doc.RootElement.EnumerateArray())
                {
                    string mediaType = GetString(el, "media_type");
                    list.Add(new StoryItem
                    {
                        Id = GetString(el, "id"),
                        UserId = GetString(el, "user_id"),
                        AuthorName = GetString(el, "author_name"),
                        AuthorAvatar = GetString(el, "author_avatar"),
                        MediaUrl = GetString(el, "media_url"),
                        MediaType = string.IsNullOrWhiteSpace(mediaType) ? "image" : mediaType,
                        DurationSeconds = GetInt(el, "duration_seconds", 5),
                        CreatedAt = GetDateTime(el, "created_at")
                    });
                }
            }
            return list;
        }

        public static Task CreateStoryAsync(string mediaUrl, string mediaType, int durationSeconds)
        {
            string json = $"{{\"user_id\":\"{EscapeJson(GetCurrentUserId())}\",\"media_url\":\"{EscapeJson(mediaUrl)}\",\"media_type\":\"{EscapeJson(mediaType)}\",\"duration_seconds\":{durationSeconds}}}";
            return SendRequestAsync(HttpMethod.Post, "/rest/v1/stories", json, "Lỗi đăng Story");
        }

        public static Task DeleteStoryAsync(string storyId)
        {
            return SendRequestAsync(HttpMethod.Delete, "/rest/v1/stories?id=eq." + storyId, null, "Lỗi xóa Story");
        }

        public static async Task<ToggleLikeResult> GetStoryLikeInfoAsync(string storyId)
        {
            string body = await SendRequestAsync(
                HttpMethod.Post,
                "/rest/v1/rpc/get_story_like_info",
                $"{{\"p_story_id\":\"{EscapeJson(storyId)}\"}}",
                "Lỗi tải lượt tim Story"
            );

            using (JsonDocument doc = JsonDocument.Parse(body))
            {
                JsonElement el = doc.RootElement.ValueKind == JsonValueKind.Array && doc.RootElement.GetArrayLength() > 0
                    ? doc.RootElement[0]
                    : doc.RootElement;

                return new ToggleLikeResult
                {
                    LikeCount = GetInt(el, "like_count", 0),
                    IsLiked = GetBool(el, "is_liked")
                };
            }
        }

        public static async Task<ToggleLikeResult> ToggleStoryLikeAsync(string storyId)
        {
            string body = await SendRequestAsync(
                HttpMethod.Post,
                "/rest/v1/rpc/toggle_story_like",
                $"{{\"p_story_id\":\"{EscapeJson(storyId)}\"}}",
                "Lỗi thả tim Story"
            );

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

        // ================= POSTS (FEED) =================

        public static async Task<List<PostItem>> GetFeedAsync()
        {
            string body = await SendRequestAsync(HttpMethod.Post, "/rest/v1/rpc/get_home_feed", "{}", "Lỗi tải bảng tin");
            var list = new List<PostItem>();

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
            return list;
        }

        public static Task CreatePostAsync(string caption, string imageUrl, string privacy = "public")
        {
            string imgPart = string.IsNullOrEmpty(imageUrl) ? "null" : "\"" + EscapeJson(imageUrl) + "\"";
            string json = $"{{\"user_id\":\"{EscapeJson(GetCurrentUserId())}\",\"caption\":\"{EscapeJson(caption ?? "")}\",\"image_url\":{imgPart},\"privacy\":\"{EscapeJson(privacy ?? "public")}\"}}";
            return SendRequestAsync(HttpMethod.Post, "/rest/v1/posts", json, "Lỗi đăng bài");
        }

        public static Task UpdatePostAsync(string postId, string newCaption)
        {
            string json = $"{{\"caption\":\"{EscapeJson(newCaption ?? "")}\"}}";
            return SendRequestAsync(new HttpMethod("PATCH"), "/rest/v1/posts?id=eq." + postId, json, "Lỗi cập nhật bài viết");
        }

        public static Task UpdatePostFullAsync(string postId, string newCaption, string newImageUrl, string newPrivacy)
        {
            string imgPart = string.IsNullOrEmpty(newImageUrl) ? "null" : "\"" + EscapeJson(newImageUrl) + "\"";
            string json = $"{{\"caption\":\"{EscapeJson(newCaption ?? "")}\",\"image_url\":{imgPart},\"privacy\":\"{EscapeJson(newPrivacy ?? "public")}\"}}";
            return SendRequestAsync(new HttpMethod("PATCH"), "/rest/v1/posts?id=eq." + postId, json, "Lỗi cập nhật bài viết");
        }

        public static Task DeletePostAsync(string postId)
        {
            return SendRequestAsync(HttpMethod.Delete, "/rest/v1/posts?id=eq." + postId, null, "Lỗi xóa bài viết");
        }

        // ================= LIKES =================

        public static async Task<ToggleLikeResult> ToggleLikeAsync(string postId)
        {
            string body = await SendRequestAsync(HttpMethod.Post, "/rest/v1/rpc/toggle_post_like", $"{{\"p_post_id\":\"{EscapeJson(postId)}\"}}", "Lỗi thả thích");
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

        public static async Task<List<string>> GetPostLikesAsync(string postId)
        {
            string body = await SendRequestAsync(HttpMethod.Post, "/rest/v1/rpc/get_post_likes", $"{{\"p_post_id\":\"{EscapeJson(postId)}\"}}", "Lỗi tải danh sách lượt thích");
            var names = new List<string>();
            using (JsonDocument doc = JsonDocument.Parse(body))
            {
                foreach (JsonElement el in doc.RootElement.EnumerateArray())
                {
                    string name = GetString(el, "display_name");
                    if (!string.IsNullOrWhiteSpace(name)) names.Add(name);
                }
            }
            return names;
        }

        // ================= COMMENTS =================

        public static async Task<List<CommentItem>> GetCommentsAsync(string postId)
        {
            string body = await SendRequestAsync(HttpMethod.Post, "/rest/v1/rpc/get_post_comments", $"{{\"p_post_id\":\"{EscapeJson(postId)}\"}}", "Lỗi tải bình luận");
            var list = new List<CommentItem>();

            using (JsonDocument doc = JsonDocument.Parse(body))
            {
                foreach (JsonElement el in doc.RootElement.EnumerateArray())
                {
                    string authorName = GetString(el, "author_name");
                    if (string.IsNullOrWhiteSpace(authorName)) authorName = GetString(el, "display_name");

                    string authorAvatar = GetString(el, "author_avatar");
                    if (string.IsNullOrWhiteSpace(authorAvatar)) authorAvatar = GetString(el, "avatar_url");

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
            return list;
        }

        public static Task AddCommentAsync(string postId, string content)
        {
            string json = $"{{\"post_id\":\"{EscapeJson(postId)}\",\"user_id\":\"{EscapeJson(GetCurrentUserId())}\",\"content\":\"{EscapeJson(content.Trim())}\"}}";
            return SendRequestAsync(HttpMethod.Post, "/rest/v1/post_comments", json, "Lỗi gửi bình luận");
        }

        public static Task UpdateCommentAsync(string commentId, string newContent)
        {
            string json = $"{{\"content\":\"{EscapeJson(newContent.Trim())}\"}}";
            return SendRequestAsync(new HttpMethod("PATCH"), "/rest/v1/post_comments?id=eq." + commentId, json, "Lỗi sửa bình luận");
        }

        public static Task DeleteCommentAsync(string commentId)
        {
            return SendRequestAsync(HttpMethod.Delete, "/rest/v1/post_comments?id=eq." + commentId, null, "Lỗi xóa bình luận");
        }

        // ================= JSON HELPERS =================

        private static string GetString(JsonElement el, string prop)
        {
            return el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String
                ? val.GetString() ?? ""
                : "";
        }

        private static int GetInt(JsonElement el, string prop, int fallback)
        {
            if (el.TryGetProperty(prop, out JsonElement val))
            {
                if (val.ValueKind == JsonValueKind.Number && val.TryGetInt32(out int num)) return num;
                if (val.ValueKind == JsonValueKind.String && int.TryParse(val.GetString(), out int parsed)) return parsed;
            }
            return fallback;
        }

        private static bool GetBool(JsonElement el, string prop)
        {
            return el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.True;
        }

        private static DateTime GetDateTime(JsonElement el, string prop)
        {
            if (el.TryGetProperty(prop, out JsonElement val) && val.ValueKind == JsonValueKind.String && DateTime.TryParse(val.GetString(), out DateTime dt))
                return dt;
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
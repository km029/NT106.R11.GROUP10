using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    public class ChatMessageItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sender_id")]
        public string SenderId { get; set; }

        [JsonProperty("receiver_id")]
        public string ReceiverId { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("is_seen")]
        public bool IsSeen { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }

        // Các trường mới phục vụ gửi/nhận ảnh và video
        [JsonProperty("message_type")]
        public string MessageType { get; set; } = "text";

        [JsonProperty("media_url")]
        public string MediaUrl { get; set; }

        [JsonProperty("file_name")]
        public string FileName { get; set; }

        [JsonProperty("file_size")]
        public long? FileSize { get; set; }
    }

    internal static class SupabaseChatService
    {
        private const string MediaBucket = "chat-media";

        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        // HttpClient riêng có timeout dài hơn (2 phút) cho thao tác upload ảnh/video
        private static readonly HttpClient UploadHttp = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(2)
        };

        private static string BaseUrl => SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/messages";
        private static string StorageBaseUrl => SupabaseConfig.ProjectUrl.TrimEnd('/') + "/storage/v1/object";

        private static HttpRequestMessage CreateRequest(HttpMethod method, string url)
        {
            if (string.IsNullOrWhiteSpace(SupabaseAuthService.CurrentUserId) ||
                string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
            {
                throw new InvalidOperationException("Bạn chưa đăng nhập.");
            }

            var request = new HttpRequestMessage(method, url);
            request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
            request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
            return request;
        }

        /// Tải N tin nhắn gần nhất giữa mình và người kia (mặc định 50 tin)

        internal static async Task<List<ChatMessageItem>> GetMessagesAsync(string otherUserId, int limit = 50)
        {
            string myId = SupabaseAuthService.CurrentUserId;
            string filter = $"or=(and(sender_id.eq.{myId},receiver_id.eq.{otherUserId}),and(sender_id.eq.{otherUserId},receiver_id.eq.{myId}))";
            string url = $"{BaseUrl}?select=*&{filter}&order=created_at.desc&limit={limit}";

            using (var request = CreateRequest(HttpMethod.Get, url))
            using (HttpResponseMessage response = await Http.SendAsync(request))
            {
                string body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    throw new Exception("Không tải được tin nhắn: " + body);

                var list = JsonConvert.DeserializeObject<List<ChatMessageItem>>(body) ?? new List<ChatMessageItem>();
                list.Reverse(); // Đảo lại để tin cũ ở trên, tin mới nhất ở dưới
                return list;
            }
        }


        /// Chỉ tải các tin nhắn mới hơn mốc thời gian afterUtc (tiết kiệm Egress)

        internal static async Task<List<ChatMessageItem>> GetNewMessagesAsync(string otherUserId, DateTime afterUtc)
        {
            string myId = SupabaseAuthService.CurrentUserId;
            string isoTime = Uri.EscapeDataString(afterUtc.ToUniversalTime().ToString("o"));
            string filter = $"or=(and(sender_id.eq.{myId},receiver_id.eq.{otherUserId}),and(sender_id.eq.{otherUserId},receiver_id.eq.{myId}))";
            string url = $"{BaseUrl}?select=*&{filter}&created_at=gt.{isoTime}&order=created_at.asc";

            using (var request = CreateRequest(HttpMethod.Get, url))
            using (HttpResponseMessage response = await Http.SendAsync(request))
            {
                string body = await response.Content.ReadAsStringAsync();
                if (!response.IsSuccessStatusCode)
                    return new List<ChatMessageItem>();

                return JsonConvert.DeserializeObject<List<ChatMessageItem>>(body) ?? new List<ChatMessageItem>();
            }
        }


        /// Gửi tin nhắn văn bản mới và trả về object vừa lưu (có sẵn Id và CreatedAt từ server)

        internal static async Task<ChatMessageItem> SendMessageAsync(string receiverId, string content)
        {
            string json = JsonConvert.SerializeObject(new
            {
                sender_id = SupabaseAuthService.CurrentUserId,
                receiver_id = receiverId,
                content = content,
                message_type = "text"
            });

            using (var request = CreateRequest(HttpMethod.Post, BaseUrl))
            {
                request.Headers.Add("Prefer", "return=representation");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Gửi tin nhắn thất bại: " + body);

                    var list = JsonConvert.DeserializeObject<List<ChatMessageItem>>(body);
                    return list?.FirstOrDefault();
                }
            }
        }


        /// Tải file ảnh hoặc video (đã nén) lên bucket public chat-media và trả về URL công khai

        internal static async Task<string> UploadMediaAsync(string localFilePath, string contentType, string folder)
        {
            if (string.IsNullOrWhiteSpace(localFilePath) || !File.Exists(localFilePath))
                throw new FileNotFoundException("Không tìm thấy file media để tải lên.", localFilePath);

            string ext = Path.GetExtension(localFilePath)?.ToLowerInvariant() ?? "";
            string safeFolder = string.IsNullOrWhiteSpace(folder) ? "misc" : folder.Trim('/');
            string objectPath = $"{safeFolder}/{SupabaseAuthService.CurrentUserId}_{Guid.NewGuid():N}{ext}";
            string uploadUrl = $"{StorageBaseUrl}/{MediaBucket}/{objectPath}";

            byte[] fileBytes = await Task.Run(() => File.ReadAllBytes(localFilePath));

            using (var request = CreateRequest(HttpMethod.Post, uploadUrl))
            {
                request.Headers.Add("x-upsert", "true");
                var content = new ByteArrayContent(fileBytes);
                content.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                request.Content = content;

                using (HttpResponseMessage response = await UploadHttp.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Tải file lên Storage thất bại: " + body);
                }
            }

            return $"{StorageBaseUrl}/public/{MediaBucket}/{objectPath}";
        }


        /// Lưu tin nhắn ảnh/video vào bảng messages (content để rỗng để chỉ hiển thị đúng media)

        internal static async Task<ChatMessageItem> SendMediaMessageAsync(
            string receiverId,
            string messageType,
            string mediaUrl,
            string fileName,
            long fileSize)
        {
            string json = JsonConvert.SerializeObject(new
            {
                sender_id = SupabaseAuthService.CurrentUserId,
                receiver_id = receiverId,
                content = "",
                message_type = messageType,
                media_url = mediaUrl,
                file_name = fileName,
                file_size = fileSize
            });

            using (var request = CreateRequest(HttpMethod.Post, BaseUrl))
            {
                request.Headers.Add("Prefer", "return=representation");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lưu tin nhắn media thất bại: " + body);

                    var list = JsonConvert.DeserializeObject<List<ChatMessageItem>>(body);
                    return list?.FirstOrDefault();
                }
            }
        }


        /// Xóa file media trên bucket chat-media khi người dùng thu hồi tin nhắn (bỏ qua nếu không xóa được)

        internal static async Task DeleteMediaByUrlAsync(string mediaUrl)
        {
            if (string.IsNullOrWhiteSpace(mediaUrl))
                return;

            string marker = $"/storage/v1/object/public/{MediaBucket}/";
            int idx = mediaUrl.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx < 0)
                return;

            string objectPath = mediaUrl.Substring(idx + marker.Length);
            if (string.IsNullOrWhiteSpace(objectPath))
                return;

            string deleteUrl = $"{StorageBaseUrl}/{MediaBucket}/{objectPath}";
            try
            {
                using (var request = CreateRequest(HttpMethod.Delete, deleteUrl))
                using (await Http.SendAsync(request))
                {
                }
            }
            catch
            {
            }
        }


        /// Đánh dấu tất cả tin nhắn người kia gửi cho mình là Đã xem (is_seen = true)

        internal static async Task MarkAsSeenAsync(string otherUserId)
        {
            string myId = SupabaseAuthService.CurrentUserId;
            string url = $"{BaseUrl}?sender_id=eq.{otherUserId}&receiver_id=eq.{myId}&is_seen=eq.false";
            string json = JsonConvert.SerializeObject(new { is_seen = true });

            using (var request = CreateRequest(new HttpMethod("PATCH"), url))
            {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                await Http.SendAsync(request);
            }
        }


        /// Kiểm tra xem 1 tin nhắn cụ thể mình gửi đã được bên kia xem chưa

        internal static async Task<bool> IsMessageSeenAsync(string messageId)
        {
            string url = $"{BaseUrl}?id=eq.{messageId}&select=is_seen";

            using (var request = CreateRequest(HttpMethod.Get, url))
            using (HttpResponseMessage response = await Http.SendAsync(request))
            {
                if (!response.IsSuccessStatusCode) return false;
                string body = await response.Content.ReadAsStringAsync();
                var list = JsonConvert.DeserializeObject<List<ChatMessageItem>>(body);
                return list?.FirstOrDefault()?.IsSeen ?? false;
            }
        }


        /// Thu hồi tin nhắn (xóa hẳn khỏi bảng messages)

        internal static async Task<bool> DeleteMessageAsync(string messageId)
        {
            string url = $"{BaseUrl}?id=eq.{messageId}";

            using (var request = CreateRequest(HttpMethod.Delete, url))
            using (HttpResponseMessage response = await Http.SendAsync(request))
            {
                return response.IsSuccessStatusCode;
            }
        }
        /// Gọi RPC lấy đúng 1 tin nhắn mới nhất của mỗi người đã từng nhắn tin với mình
        internal static async Task<Dictionary<string, ChatMessageItem>> GetLatestMessagesMapAsync()
        {
            string myId = SupabaseAuthService.CurrentUserId;
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_latest_messages";
            string json = JsonConvert.SerializeObject(new { p_user_id = myId });

            var result = new Dictionary<string, ChatMessageItem>();

            using (var request = CreateRequest(HttpMethod.Post, url))
            {
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");
                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return result;

                    string body = await response.Content.ReadAsStringAsync();
                    var messages = JsonConvert.DeserializeObject<List<ChatMessageItem>>(body) ?? new List<ChatMessageItem>();

                    foreach (var msg in messages)
                    {
                        string otherId = string.Equals(msg.SenderId, myId, StringComparison.OrdinalIgnoreCase)
                            ? msg.ReceiverId
                            : msg.SenderId;

                        if (!string.IsNullOrWhiteSpace(otherId))
                            result[otherId] = msg;
                    }
                }
            }

            return result;
        }
    }
}
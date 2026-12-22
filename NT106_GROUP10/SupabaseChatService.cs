using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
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
    }

    internal static class SupabaseChatService
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        private static string BaseUrl => SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/messages";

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

     
        /// Gửi tin nhắn mới và trả về object vừa lưu (có sẵn Id và CreatedAt từ server)
   
        internal static async Task<ChatMessageItem> SendMessageAsync(string receiverId, string content)
        {
            string json = JsonConvert.SerializeObject(new
            {
                sender_id = SupabaseAuthService.CurrentUserId,
                receiver_id = receiverId,
                content = content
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
    }
}
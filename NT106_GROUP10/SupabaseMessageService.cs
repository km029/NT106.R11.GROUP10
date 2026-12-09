using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    internal class DirectMessageItem
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sender_id")]
        public string SenderId { get; set; }

        [JsonProperty("receiver_id")]
        public string ReceiverId { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("is_read")]
        public bool IsRead { get; set; }

        [JsonProperty("created_at")]
        public DateTime CreatedAt { get; set; }
    }

    internal class ConversationSummary
    {
        public string FriendId { get; set; }
        public string LastMessage { get; set; }
        public DateTime LastMessageAt { get; set; }
        public bool LastMessageIsMine { get; set; }
        public int UnreadCount { get; set; }
    }

    internal static class SupabaseMessageService
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        internal static async Task<List<DirectMessageItem>> GetConversationAsync(string friendId)
        {
            if (string.IsNullOrWhiteSpace(friendId))
                return new List<DirectMessageItem>();

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
                return new List<DirectMessageItem>();

            string filter =
                "or=(and(sender_id.eq." + currentUserId + ",receiver_id.eq." + friendId + ")," +
                "and(sender_id.eq." + friendId + ",receiver_id.eq." + currentUserId + "))";

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                + "/rest/v1/direct_messages?"
                + filter
                + "&select=id,sender_id,receiver_id,content,is_read,created_at"
                + "&order=created_at.asc"
                + "&limit=300";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Không thể tải tin nhắn (HTTP " + (int)response.StatusCode + "): " + body);

                    var items = JsonConvert.DeserializeObject<List<DirectMessageItem>>(body);
                    return items ?? new List<DirectMessageItem>();
                }
            }
        }

        internal static async Task SendMessageAsync(string receiverId, string content)
        {
            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
                throw new Exception("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");

            if (string.IsNullOrWhiteSpace(receiverId))
                throw new Exception("Không xác định được người nhận.");

            string text = (content ?? "").Trim();
            if (string.IsNullOrWhiteSpace(text))
                throw new Exception("Vui lòng nhập nội dung tin nhắn.");

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/direct_messages";
            string json = JsonConvert.SerializeObject(new
            {
                sender_id = currentUserId,
                receiver_id = receiverId,
                content = text
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Headers.Add("Prefer", "return=minimal");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        throw new Exception("Không thể gửi tin nhắn (HTTP " + (int)response.StatusCode + "): " + body);
                    }
                }
            }
        }

        internal static async Task MarkConversationReadAsync(string friendId)
        {
            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(friendId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
                return;

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                + "/rest/v1/direct_messages?sender_id=eq." + friendId
                + "&receiver_id=eq." + currentUserId
                + "&is_read=eq.false";

            string json = JsonConvert.SerializeObject(new { is_read = true });

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    // Không chặn luồng chat nếu đánh dấu đã đọc thất bại.
                    await response.Content.ReadAsStringAsync();
                }
            }
        }

        // Lấy tóm tắt hội thoại (tin cuối + số chưa đọc) cho người dùng hiện tại.
        internal static async Task<Dictionary<string, ConversationSummary>> GetConversationSummariesAsync()
        {
            var map = new Dictionary<string, ConversationSummary>(StringComparer.OrdinalIgnoreCase);

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
                return map;

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                + "/rest/v1/direct_messages?"
                + "or=(sender_id.eq." + currentUserId + ",receiver_id.eq." + currentUserId + ")"
                + "&select=id,sender_id,receiver_id,content,is_read,created_at"
                + "&order=created_at.desc"
                + "&limit=1000";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Không thể tải tóm tắt tin nhắn (HTTP " + (int)response.StatusCode + "): " + body);

                    var items = JsonConvert.DeserializeObject<List<DirectMessageItem>>(body) ?? new List<DirectMessageItem>();

                    foreach (var msg in items)
                    {
                        bool mine = string.Equals(msg.SenderId, currentUserId, StringComparison.OrdinalIgnoreCase);
                        string friendId = mine ? msg.ReceiverId : msg.SenderId;
                        if (string.IsNullOrWhiteSpace(friendId)) continue;

                        if (!map.TryGetValue(friendId, out var summary))
                        {
                            summary = new ConversationSummary
                            {
                                FriendId = friendId,
                                LastMessage = msg.Content ?? "",
                                LastMessageAt = msg.CreatedAt,
                                LastMessageIsMine = mine,
                                UnreadCount = 0
                            };
                            map[friendId] = summary;
                        }

                        // Tin chưa đọc là tin do bạn bè gửi cho mình.
                        if (!mine && !msg.IsRead)
                            summary.UnreadCount++;
                    }
                }
            }

            return map;
        }

        // Xóa toàn bộ đoạn chat 1-1 giữa user hiện tại và friendId.
        internal static async Task DeleteConversationAsync(string friendId)
        {
            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(friendId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
                throw new Exception("Phiên đăng nhập không hợp lệ.");

            string filter =
                "or=(and(sender_id.eq." + currentUserId + ",receiver_id.eq." + friendId + ")," +
                "and(sender_id.eq." + friendId + ",receiver_id.eq." + currentUserId + "))";

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/direct_messages?" + filter;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Headers.Add("Prefer", "return=minimal");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        throw new Exception("Không thể xóa đoạn chat (HTTP " + (int)response.StatusCode + "): " + body);
                    }
                }
            }
        }
    }
}

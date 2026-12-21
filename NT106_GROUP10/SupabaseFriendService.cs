using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace NT106_GROUP10
{
    internal class UserSearchResult
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("display_name")]
        public string DisplayName { get; set; }

        [JsonProperty("avatar_url")]
        public string AvatarUrl { get; set; }

        [JsonProperty("bio")]
        public string Bio { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("friendship_id")]
        public string FriendshipId { get; set; }

        [JsonProperty("friend_status")]
        public string FriendStatus { get; set; }
    }

    internal static class SupabaseFriendService
    {
        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        internal static async Task<List<UserSearchResult>> SearchUsersAsync(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword) || string.IsNullOrEmpty(SupabaseAuthService.AccessToken))
                return new List<UserSearchResult>();

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/search_users";

            string json = JsonConvert.SerializeObject(new
            {
                p_keyword = keyword.Trim()
            });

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
                        throw new Exception("Lỗi tìm kiếm (HTTP " + (int)response.StatusCode + "): " + err);
                    }

                    string body = await response.Content.ReadAsStringAsync();
                    var results = JsonConvert.DeserializeObject<List<UserSearchResult>>(body);
                    return results ?? new List<UserSearchResult>();
                }
            }
        }

        private static string GetCurrentUserIdFromToken()
        {
            string token = SupabaseAuthService.AccessToken;
            if (string.IsNullOrEmpty(token))
                throw new Exception("Bạn chưa đăng nhập.");

            string[] parts = token.Split('.');
            if (parts.Length < 2)
                throw new Exception("Token đăng nhập không hợp lệ.");

            string payload = parts[1].Replace('-', '+').Replace('_', '/');
            switch (payload.Length % 4)
            {
                case 2: payload += "=="; break;
                case 3: payload += "="; break;
            }

            string json = Encoding.UTF8.GetString(Convert.FromBase64String(payload));
            var claims = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);

            if (claims != null && claims.ContainsKey("sub") && claims["sub"] != null)
                return claims["sub"].ToString();

            throw new Exception("Không xác định được ID người dùng hiện tại.");
        }

        internal static async Task<(string FriendshipId, string FriendStatus)> GetFriendStatusAsync(string targetUserId)
        {
            if (string.IsNullOrWhiteSpace(targetUserId) || string.IsNullOrEmpty(SupabaseAuthService.AccessToken))
                return (null, "none");

            string currentUserId = GetCurrentUserIdFromToken();
            string filter =
                $"or=(and(requester_id.eq.{currentUserId},addressee_id.eq.{targetUserId}),and(requester_id.eq.{targetUserId},addressee_id.eq.{currentUserId}))";
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/friendships?select=id,requester_id,addressee_id,status&" + filter + "&limit=1";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return (null, "none");

                    string body = await response.Content.ReadAsStringAsync();
                    var rows = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(body);
                    if (rows == null || rows.Count == 0)
                        return (null, "none");

                    var row = rows[0];
                    string id = row.ContainsKey("id") ? row["id"]?.ToString() : null;
                    string requesterId = row.ContainsKey("requester_id") ? row["requester_id"]?.ToString() : "";
                    string status = (row.ContainsKey("status") ? row["status"]?.ToString() : "")?.ToLowerInvariant();

                    if (status == "accepted")
                        return (id, "accepted");

                    if (status == "pending")
                    {
                        bool sentByMe = string.Equals(requesterId, currentUserId, StringComparison.OrdinalIgnoreCase);
                        return (id, sentByMe ? "pending_sent" : "pending_received");
                    }

                    return (id, "none");
                }
            }
        }

        internal static async Task<string> SendFriendRequestAsync(string targetUserId)
        {
            string currentUserId = GetCurrentUserIdFromToken();
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/friendships";

            string json = JsonConvert.SerializeObject(new
            {
                requester_id = currentUserId,
                addressee_id = targetUserId,
                status = "pending"
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Headers.Add("Prefer", "return=representation");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi gửi lời mời (HTTP " + (int)response.StatusCode + "): " + body);

                    var createdRows = JsonConvert.DeserializeObject<List<Dictionary<string, object>>>(body);
                    if (createdRows != null && createdRows.Count > 0 && createdRows[0].ContainsKey("id"))
                        return createdRows[0]["id"]?.ToString();

                    return null;
                }
            }
        }

        internal static async Task AcceptFriendRequestAsync(string friendshipId, string senderUserId)
        {
            string currentUserId = GetCurrentUserIdFromToken();

            string filter = !string.IsNullOrEmpty(friendshipId)
                ? "id=eq." + friendshipId
                : "requester_id=eq." + senderUserId + "&addressee_id=eq." + currentUserId + "&status=eq.pending";

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/friendships?" + filter;
            string json = JsonConvert.SerializeObject(new { status = "accepted" });

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi chấp nhận kết bạn (HTTP " + (int)response.StatusCode + "): " + body);
                    }
                }
            }
        }

        internal static async Task CancelFriendRequestAsync(string friendshipId, string targetUserId)
        {
            string currentUserId = GetCurrentUserIdFromToken();

            string filter = !string.IsNullOrEmpty(friendshipId)
                ? "id=eq." + friendshipId
                : "requester_id=eq." + currentUserId + "&addressee_id=eq." + targetUserId + "&status=eq.pending";

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/friendships?" + filter;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi hủy lời mời (HTTP " + (int)response.StatusCode + "): " + body);
                    }
                }
            }
        }

        internal static async Task<List<UserSearchResult>> GetFriendsAsync()
        {
            if (string.IsNullOrEmpty(SupabaseAuthService.AccessToken))
                return new List<UserSearchResult>();

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/rpc/get_my_friends";

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);
                request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi tải danh sách bạn bè (HTTP " + (int)response.StatusCode + "): " + err);
                    }

                    string body = await response.Content.ReadAsStringAsync();
                    var results = JsonConvert.DeserializeObject<List<UserSearchResult>>(body);
                    return results ?? new List<UserSearchResult>();
                }
            }
        }

        internal static async Task UnfriendAsync(string friendshipId, string friendUserId)
        {
            string currentUserId = GetCurrentUserIdFromToken();

            string filter = !string.IsNullOrEmpty(friendshipId)
                ? "id=eq." + friendshipId
                : $"or=(and(requester_id.eq.{currentUserId},addressee_id.eq.{friendUserId}),and(requester_id.eq.{friendUserId},addressee_id.eq.{currentUserId}))";

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/rest/v1/friendships?" + filter;

            using (var request = new HttpRequestMessage(HttpMethod.Delete, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseAuthService.AccessToken);

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string body = await response.Content.ReadAsStringAsync();
                        throw new Exception("Lỗi hủy kết bạn (HTTP " + (int)response.StatusCode + "): " + body);
                    }
                }
            }
        }
    }
}
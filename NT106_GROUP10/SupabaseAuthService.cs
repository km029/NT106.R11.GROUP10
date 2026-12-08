using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    internal static class SupabaseAuthService
    {
        private const string AvatarBucket = "avatars";
        internal const string DefaultAvatarUrl = "https://lsrfjfimhjyvxcswdvai.supabase.co/storage/v1/object/public/avatars/Avatar_Default_145px.png";

        private static readonly HttpClient Http = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(20)
        };

        internal static string AccessToken { get; private set; }
        internal static string RefreshToken { get; private set; }
        internal static string CurrentUserId { get; private set; }
        internal static string CurrentUserEmail { get; private set; }

        // Hàm dùng chung kiểm tra mật khẩu: >= 8 ký tự, hoa, thường, số, ký tự đặc biệt
        internal static bool IsValidPassword(string password)
        {
            if (string.IsNullOrEmpty(password)) return false;

            bool hasMinLength = password.Length >= 8;
            bool hasUpper = password.Any(char.IsUpper);
            bool hasLower = password.Any(char.IsLower);
            bool hasDigit = password.Any(char.IsDigit);
            bool hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch) && !char.IsWhiteSpace(ch));

            return hasMinLength && hasUpper && hasLower && hasDigit && hasSpecial;
        }

        internal static async Task<bool> AccountExistsAsync(string usernameOrEmail)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/rest/v1/rpc/check_account_exists";

            string json = JsonConvert.SerializeObject(new
            {
                p_input = usernameOrEmail.Trim()
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return false;

                    string body = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<bool>(body);
                }
            }
        }

        internal static async Task<string> CheckDuplicateAsync(string username, string email)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/rest/v1/rpc/check_registration_duplicate";

            string json = JsonConvert.SerializeObject(new
            {
                p_username = username,
                p_email = email
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return "OK";

                    string body = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<string>(body);
                }
            }
        }

        internal static async Task SignUpAsync(
            string username, string email, string password)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/auth/v1/signup";

            string json = JsonConvert.SerializeObject(new
            {
                email = email,
                password = password,
                data = new
                {
                    username = username,
                    avatar_url = DefaultAvatarUrl

                }

            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string errorBody = await response.Content.ReadAsStringAsync();
                        throw new Exception(
                            "Supabase trả về HTTP " + (int)response.StatusCode + ": " + errorBody);
                    }
                }
            }
        }

        private static async Task<string> GetEmailByUsernameAsync(string username)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/rest/v1/rpc/get_email_by_username";

            string json = JsonConvert.SerializeObject(new
            {
                p_username = username
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return null;

                    string body = await response.Content.ReadAsStringAsync();
                    return JsonConvert.DeserializeObject<string>(body);
                }
            }
        }

        internal static async Task<string> SignInAsync(string usernameOrEmail, string password)
        {
            string input = usernameOrEmail.Trim();

            // 1. Kiểm tra tài khoản (username hoặc email) đã tồn tại chưa
            bool exists = await AccountExistsAsync(input);
            if (!exists)
            {
                throw new InvalidOperationException("ACCOUNT_NOT_FOUND");
            }

            // 2. Nếu là username thì quy đổi sang email
            string emailToLogin = input;
            if (!emailToLogin.Contains("@"))
            {
                emailToLogin = await GetEmailByUsernameAsync(emailToLogin);
                if (string.IsNullOrWhiteSpace(emailToLogin))
                {
                    throw new InvalidOperationException("ACCOUNT_NOT_FOUND");
                }
            }

            // 3. Tiến hành đăng nhập
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/auth/v1/token?grant_type=password";

            string json = JsonConvert.SerializeObject(new
            {
                email = emailToLogin,
                password = password
            });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        if (body.IndexOf("Email not confirmed", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            throw new InvalidOperationException("EMAIL_NOT_CONFIRMED");
                        }
                        throw new InvalidOperationException("WRONG_CREDENTIALS");
                    }

                    JObject result = JObject.Parse(body);

                    string accessToken = (string)result["access_token"];
                    string refreshToken = (string)result["refresh_token"];

                    if (string.IsNullOrEmpty(accessToken))
                    {
                        throw new InvalidOperationException("WRONG_CREDENTIALS");
                    }

                    AccessToken = accessToken;
                    RefreshToken = refreshToken;
                    CurrentUserId = (string)result["user"]?["id"];
                    CurrentUserEmail = (string)result["user"]?["email"] ?? emailToLogin;

                    await UpdateUserPresenceAsync("online");

                    return CurrentUserId;
                }
            }
        }

        internal static async Task<JObject> GetCurrentProfileAsync()
        {
            if (string.IsNullOrWhiteSpace(CurrentUserId))
                return null;

            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/rest/v1/profiles?id=eq." + Uri.EscapeDataString(CurrentUserId)
                         + "&select=*";

            using (var request = new HttpRequestMessage(HttpMethod.Get, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                if (!string.IsNullOrWhiteSpace(AccessToken))
                {
                    request.Headers.Add("Authorization", "Bearer " + AccessToken);
                }
                else
                {
                    request.Headers.Add("Authorization", "Bearer " + SupabaseConfig.PublishableKey);
                }

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                        return null;

                    string body = await response.Content.ReadAsStringAsync();
                    JArray arr = JArray.Parse(body);
                    JObject profile = arr.FirstOrDefault() as JObject;
                    if (profile != null && string.IsNullOrWhiteSpace((string)profile["avatar_url"]))
                    {
                        profile["avatar_url"] = DefaultAvatarUrl;
                        _ = UpdateProfileAsync(null, null, DefaultAvatarUrl);
                    }
                    return profile;
                }
            }
        }

        internal static async Task<string> UploadAvatarAsync(string filePath)
        {
            if (string.IsNullOrWhiteSpace(CurrentUserId) || string.IsNullOrWhiteSpace(AccessToken))
                throw new InvalidOperationException("Bạn chưa đăng nhập.");

            string ext = Path.GetExtension(filePath)?.ToLowerInvariant();
            if (string.IsNullOrEmpty(ext)) ext = ".png";

            string contentType = "image/png";
            if (ext == ".jpg" || ext == ".jpeg") contentType = "image/jpeg";
            else if (ext == ".webp") contentType = "image/webp";
            else if (ext == ".gif") contentType = "image/gif";

            string objectPath = $"{CurrentUserId}/avatar_{DateTimeOffset.UtcNow.ToUnixTimeSeconds()}{ext}";
            string baseUrl = SupabaseConfig.ProjectUrl.TrimEnd('/');
            string uploadUrl = $"{baseUrl}/storage/v1/object/{AvatarBucket}/{objectPath}";

            byte[] fileBytes = File.ReadAllBytes(filePath);

            using (var request = new HttpRequestMessage(HttpMethod.Post, uploadUrl))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + AccessToken);
                request.Headers.Add("x-upsert", "true");

                var byteContent = new ByteArrayContent(fileBytes);
                byteContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
                request.Content = byteContent;

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        string err = await response.Content.ReadAsStringAsync();
                        throw new Exception("Upload ảnh thất bại: " + err);
                    }
                }
            }

            string publicUrl = $"{baseUrl}/storage/v1/object/public/{AvatarBucket}/{objectPath}";
            await UpdateProfileAsync(null, null, publicUrl);
            return publicUrl;
        }

        internal static async Task UpdateProfileAsync(
    string username,
    string displayName,
    string avatarUrl = null,
    string bio = null,
    string gender = null)
        {
            if (string.IsNullOrWhiteSpace(CurrentUserId) || string.IsNullOrWhiteSpace(AccessToken))
                throw new InvalidOperationException("Bạn chưa đăng nhập.");

            var payload = new Dictionary<string, object>();
            if (username != null) payload["username"] = username;
            if (displayName != null) payload["display_name"] = displayName;
            if (avatarUrl != null) payload["avatar_url"] = avatarUrl;
            if (bio != null) payload["bio"] = bio;
            if (gender != null) payload["gender"] = gender;

            if (payload.Count == 0) return;

            string url = $"{SupabaseConfig.ProjectUrl.TrimEnd('/')}/rest/v1/profiles?id=eq.{CurrentUserId}";
            string json = JsonConvert.SerializeObject(payload);

            using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Add("Authorization", "Bearer " + AccessToken);
                request.Headers.Add("Prefer", "return=representation");
                request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    string body = await response.Content.ReadAsStringAsync();
                    if (!response.IsSuccessStatusCode)
                        throw new Exception("Lỗi cập nhật profile: " + body);

                    if (body.Trim() == "[]")
                        throw new Exception("Supabase chặn cập nhật (thiếu quyền UPDATE trong RLS).");
                }
            }
        }

        internal static async Task<Image> DownloadImageAsync(string imageUrl)
        {
            if (string.IsNullOrWhiteSpace(imageUrl)) return null;
            try
            {
                using (HttpResponseMessage response = await Http.GetAsync(imageUrl))
                {
                    if (!response.IsSuccessStatusCode) return null;
                    byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                    using (var ms = new MemoryStream(bytes))
                    {
                        return Image.FromStream(ms);
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        internal static async Task UpdateUserPresenceAsync(string status)
        {
            if (string.IsNullOrEmpty(AccessToken) || string.IsNullOrEmpty(CurrentUserId))
                return;

            try
            {
                string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                             + "/rest/v1/profiles?id=eq." + CurrentUserId;

                string json = JsonConvert.SerializeObject(new
                {
                    status = status,
                    last_seen_at = DateTime.UtcNow.AddHours(7).ToString("yyyy-MM-dd HH:mm:ss.ffffff")
                });

                using (var request = new HttpRequestMessage(new HttpMethod("PATCH"), url))
                {
                    request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                    request.Headers.Add("Authorization", "Bearer " + AccessToken);
                    request.Content = new StringContent(json, Encoding.UTF8, "application/json");

                    await Http.SendAsync(request);
                }
            }
            catch { }
        }

        // Hàm phục vụ đăng xuất
        internal static async Task SignOutAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(AccessToken) && !string.IsNullOrEmpty(CurrentUserId))
                {
                    // Gọi lại hàm có sẵn để cập nhật status = "offline" và last_seen_at lên bảng profiles
                    await UpdateUserPresenceAsync("offline");

                    // Gọi POST tới Supabase Auth để thu hồi AccessToken hiện tại trên server
                    string url = SupabaseConfig.ProjectUrl.TrimEnd('/') + "/auth/v1/logout";

                    using (var request = new HttpRequestMessage(HttpMethod.Post, url))
                    {
                        request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                        request.Headers.Add("Authorization", "Bearer " + AccessToken);

                        await Http.SendAsync(request);
                    }
                }
            }
            catch
            {
                // Bỏ qua lỗi mạng (ví dụ rớt Wi-Fi đúng lúc bấm đăng xuất) để không kẹt người dùng
            }
            finally
            {
                // Xóa sạch toàn bộ thông tin phiên đăng nhập đang lưu trên RAM
                AccessToken = null;
                RefreshToken = null;
                CurrentUserId = null;
                CurrentUserEmail = null;
            }
        }

        internal static async Task SendPasswordResetAsync(string email)
        {
            string url = SupabaseConfig.ProjectUrl.TrimEnd('/')
                         + "/auth/v1/recover";

            string json = JsonConvert.SerializeObject(new { email = email });

            using (var request = new HttpRequestMessage(HttpMethod.Post, url))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new InvalidOperationException(
                            "Không gửi được yêu cầu khôi phục (HTTP "
                            + (int)response.StatusCode + ").");
                    }
                }
            }
        }

        internal static async Task ResetPasswordAsync(
            string email, string code, string newPassword)
        {
            string baseUrl = SupabaseConfig.ProjectUrl.TrimEnd('/');

            string verifyJson = JsonConvert.SerializeObject(new
            {
                email = email,
                token = code,
                type = "recovery"
            });

            string recoveryAccessToken;

            using (var request = new HttpRequestMessage(
                HttpMethod.Post, baseUrl + "/auth/v1/verify"))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Content = new StringContent(
                    verifyJson, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new InvalidOperationException(
                            "Mã khôi phục không hợp lệ hoặc đã hết hạn (HTTP "
                            + (int)response.StatusCode + ").");
                    }

                    string body = await response.Content.ReadAsStringAsync();
                    JObject result = JObject.Parse(body);
                    recoveryAccessToken = (string)result["access_token"];

                    if (string.IsNullOrWhiteSpace(recoveryAccessToken))
                    {
                        throw new InvalidOperationException(
                            "Đã xác minh mã nhưng không nhận được phiên khôi phục.");
                    }
                }
            }

            string updateJson = JsonConvert.SerializeObject(new
            {
                password = newPassword
            });

            using (var request = new HttpRequestMessage(
                HttpMethod.Put, baseUrl + "/auth/v1/user"))
            {
                request.Headers.Add("apikey", SupabaseConfig.PublishableKey);
                request.Headers.Authorization =
                    new AuthenticationHeaderValue(
                        "Bearer", recoveryAccessToken);

                request.Content = new StringContent(
                    updateJson, Encoding.UTF8, "application/json");

                using (HttpResponseMessage response = await Http.SendAsync(request))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        throw new InvalidOperationException(
                            "Mã đã được xác minh nhưng chưa đổi được mật khẩu (HTTP "
                            + (int)response.StatusCode
                            + "). Có thể bạn cần yêu cầu mã mới để thử lại.");
                    }
                }
            }
        }
    }
}
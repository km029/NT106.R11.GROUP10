using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Màn hình tin nhắn 1-1 kiểu Messenger/Facebook (UserControl).
    // Giao diện nằm trong các Designer của control con, file này chỉ xử lý logic.
    public partial class MessengerControl : UserControl
    {
        private readonly List<UserSearchResult> _friends = new List<UserSearchResult>();
        private Dictionary<string, ConversationSummary> _summaries = new Dictionary<string, ConversationSummary>(StringComparer.OrdinalIgnoreCase);
        private readonly HashSet<string> _archivedFriendIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        private UserSearchResult _selectedFriend;
        private bool _loadingFriends;
        private bool _loadingMessages;
        private string _lastRenderedSignature = "";
        private string _lastListSignature = "";
        private bool _showArchived;

        public MessengerControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            sidebar.SearchTextChanged += (s, e) => RefreshConversationFilter();
            sidebar.ArchiveToggled += (s, e) => ToggleArchiveMode();
            sidebar.Conversations.SizeChanged += (s, e) => ResizeConversationItems();

            chatHeaderControl.MenuClicked += (s, e) => ShowChatMenu();

            composerControl.SendClicked += async (s, e) => await SendCurrentMessageAsync();
            composerControl.LikeClicked += async (s, e) => await SendLikeAsync();

            flpMessages.SizeChanged += (s, e) => ResizeMessageBubbles();

            emptyChatControl.SetContent("Đoạn chat của bạn", "Chọn một đoạn chat để bắt đầu nhắn tin.");
            chatHeaderControl.SetNoChat();
            sidebar.SetArchiveMode(false);

            // Khi chưa chọn đoạn chat thì khung bên phải chỉ hiện màn hình trống,
            // không hiện header/composer (giống Messenger web).
            SetChatAreaVisible(false);

            ApplyDpiLayout();
            this.Resize += (s, e) => ApplyDpiLayout();
        }

        // Sidebar cố định 380px trong Designer nhưng nội dung bên trong lại được
        // WinForms tự phóng to theo DPI (AutoScaleMode.Font). Nếu không phóng to
        // luôn bề rộng sidebar thì nội dung bị dồn/lệch và tràn ra ngoài.
        private void ApplyDpiLayout()
        {
            if (splitContainer == null) return;
            if (splitContainer.Width <= 0) return;

            // Tính theo scale thực tế của nội dung sidebar (AutoScaleDimensions lúc runtime).
            // Ở 100% DPI + font mặc định => scale = 1 => giữ nguyên 380px.
            float contentScale = 1f;
            try
            {
                if (sidebar != null && sidebar.AutoScaleDimensions.Height > 0)
                    contentScale = sidebar.CurrentAutoScaleDimensions.Height / sidebar.AutoScaleDimensions.Height;
            }
            catch { contentScale = 1f; }

            float scale = Math.Max(1f, contentScale);

            int baseWidth = 380;
            int target = (int)Math.Round(baseWidth * scale);

            // Giữ lại ít nhất 420px cho khung chat bên phải.
            int maxWidth = splitContainer.Width - splitContainer.SplitterWidth - 420;
            if (maxWidth < 320) maxWidth = splitContainer.Width - splitContainer.SplitterWidth - 320;
            if (maxWidth < 320) return;

            if (target < baseWidth) target = baseWidth;
            if (target > maxWidth) target = maxWidth;

            try
            {
                // Nới min-size khi cần (splitter bị khoá).
                int desiredPanel1Min = Math.Min(320, target);
                if (splitContainer.Panel1MinSize != desiredPanel1Min)
                    splitContainer.Panel1MinSize = desiredPanel1Min;

                int room = splitContainer.Width - splitContainer.SplitterWidth - target;
                int desiredPanel2Min = Math.Min(400, Math.Max(1, room));
                if (splitContainer.Panel2MinSize != desiredPanel2Min)
                    splitContainer.Panel2MinSize = desiredPanel2Min;

                if (splitContainer.SplitterDistance != target)
                    splitContainer.SplitterDistance = target;
            }
            catch
            {
                // bỏ qua lỗi layout tạm thời trong lúc control chưa có kích thước cuối
            }

            ResizeConversationItems();
        }

        // Hiện/ẩn phần header + ô soạn tin của khung chat bên phải.
        // Chỉ hiện khi đã chọn một đoạn chat, nhờ vậy chưa chọn chat thì
        // không còn ô nhập tin nhắn/nút Gửi nằm trơ ra.
        private void SetChatAreaVisible(bool visible)
        {
            chatHeaderControl.Visible = visible;
            pnlHeaderDivider.Visible = visible;
            composerControl.Visible = visible;
            pnlRight.PerformLayout();
        }

        internal async Task RefreshDataAsync()
        {
            await LoadFriendsAsync();
            await RefreshConversationAsync(force: true);
        }

        internal void ActivateMessenger()
        {
            tmrRefresh.Enabled = true;
            _ = RefreshDataAsync();
        }

        internal void DeactivateMessenger()
        {
            tmrRefresh.Enabled = false;
        }

        private async void MessengerControl_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            ApplyDpiLayout();
            tmrRefresh.Enabled = true;
            await RefreshDataAsync();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            if (DesignMode) return;

            if (Visible)
            {
                ApplyDpiLayout();
                tmrRefresh.Enabled = true;
                _ = RefreshDataAsync();
            }
            else
            {
                tmrRefresh.Enabled = false;
            }
        }

        private async Task LoadFriendsAsync()
        {
            if (_loadingFriends) return;

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
            {
                RenderConversationList(new List<UserSearchResult>());
                ShowNoChatSelected();
                return;
            }

            _loadingFriends = true;
            try
            {
                var friends = await SupabaseFriendService.GetFriendsAsync();
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();

                _friends.Clear();
                _friends.AddRange((friends ?? new List<UserSearchResult>())
                    .Where(f => f != null && !string.IsNullOrWhiteSpace(f.Id)));

                RenderConversationList(GetFilteredFriends());

                // Không tự mở một đoạn chat nào khi tải/refresh: chỉ mở khi người dùng bấm chọn.
                // Nhờ vậy sau khi lưu trữ, khung chat bên phải sẽ trống chứ không nhảy sang chat khác.
                if (_selectedFriend != null)
                {
                    var refreshed = _friends.FirstOrDefault(f => string.Equals(f.Id, _selectedFriend.Id, StringComparison.OrdinalIgnoreCase));
                    if (refreshed != null)
                    {
                        _selectedFriend = refreshed;
                        UpdateChatHeader(_selectedFriend);
                    }
                    else
                    {
                        _selectedFriend = null;
                        ShowNoChatSelected();
                    }
                }
                else
                {
                    ShowNoChatSelected();
                }
            }
            catch (Exception ex)
            {
                RenderConversationList(new List<UserSearchResult>());
                ShowEmptyChatMessage("Không thể tải danh sách chat", ex.Message);
            }
            finally
            {
                _loadingFriends = false;
            }
        }

        private bool IsArchived(string friendId)
        {
            return !string.IsNullOrWhiteSpace(friendId) && _archivedFriendIds.Contains(friendId);
        }

        private List<UserSearchResult> GetFilteredFriends()
        {
            string q = (sidebar.SearchText ?? "").Trim();
            bool hasQuery = !string.IsNullOrWhiteSpace(q);
            string qLower = hasQuery ? q.ToLowerInvariant() : null;

            return _friends
                .Where(f => _showArchived ? IsArchived(f.Id) : !IsArchived(f.Id))
                .Where(f => !hasQuery
                    || ((f.DisplayName ?? "").ToLowerInvariant().Contains(qLower))
                    || ((f.Username ?? "").ToLowerInvariant().Contains(qLower))
                    || (_summaries.ContainsKey(f.Id) && ((_summaries[f.Id].LastMessage ?? "").ToLowerInvariant().Contains(qLower))))
                .OrderByDescending(f => _summaries.ContainsKey(f.Id) ? _summaries[f.Id].LastMessageAt : DateTime.MinValue)
                .ThenBy(f => (f.DisplayName ?? f.Username ?? "").ToLowerInvariant())
                .ToList();
        }

        private void RefreshConversationFilter()
        {
            if (_loadingFriends) return;
            if (!this.IsHandleCreated) return;
            RenderConversationList(GetFilteredFriends());
            HighlightSelectedConversation();
        }

        private void RenderConversationList(List<UserSearchResult> friends)
        {
            var flow = sidebar.Conversations;

            string signature = BuildConversationListSignature(friends);
            if (flow.Controls.Count > 0 && string.Equals(signature, _lastListSignature, StringComparison.Ordinal))
                return;

            _lastListSignature = signature;

            flow.SuspendLayout();
            flow.Controls.Clear();

            if (friends == null || friends.Count == 0)
            {
                flow.ResumeLayout();
                sidebar.ShowEmptyList(_showArchived ? "Chưa có đoạn chat nào được lưu trữ." : "Không tìm thấy đoạn chat nào.");
                return;
            }

            sidebar.HideEmptyList();

            foreach (var friend in friends)
            {
                var item = new ConversationItemControl();
                item.Width = Math.Max(240, flow.ClientSize.Width - 8);
                item.SetSelected(_selectedFriend != null && string.Equals(_selectedFriend.Id, friend.Id, StringComparison.OrdinalIgnoreCase));
                item.SetArchived(IsArchived(friend.Id));
                UserSearchResult captured = friend;
                item.ConversationClicked += f => SelectFriend(f ?? captured);
                item.ArchiveRequested += f => ToggleArchiveForFriend(f ?? captured);
                item.DeleteRequested += f => { _ = DeleteConversationAsync(f ?? captured); };
                item.CallRequested += f => ShowComingSoon("Gọi điện thoại");
                item.VideoRequested += f => ShowComingSoon("Gọi video");
                flow.Controls.Add(item);

                // Đặt lại bề rộng sau khi Add: WinForms có thể tự scale kích thước
                // của control con theo DPI, làm dòng bị rộng hơn sidebar.
                item.Width = Math.Max(240, flow.ClientSize.Width - 8);

                _summaries.TryGetValue(friend.Id, out var summary);
                _ = item.BindAsync(friend, summary);
            }

            flow.ResumeLayout();
        }

        private string BuildConversationListSignature(List<UserSearchResult> friends)
        {
            if (friends == null || friends.Count == 0) return "";

            var sb = new System.Text.StringBuilder();
            foreach (var f in friends)
            {
                _summaries.TryGetValue(f.Id, out var s);
                sb.Append(f.Id).Append('|')
                  .Append(f.DisplayName).Append('|')
                  .Append(f.AvatarUrl).Append('|')
                  .Append(s != null ? s.LastMessage : "").Append('|')
                  .Append(s != null ? s.LastMessageAt.Ticks : 0).Append('|')
                  .Append(s != null ? s.UnreadCount : 0).Append('|')
                  .Append(s != null && s.LastMessageIsMine ? 1 : 0)
                  .Append(';');
            }
            return sb.ToString();
        }

        private void ResizeConversationItems()
        {
            var flow = sidebar.Conversations;
            foreach (Control c in flow.Controls)
            {
                if (c is ConversationItemControl)
                    c.Width = Math.Max(240, flow.ClientSize.Width - 8);
            }
        }

        private void SelectFriend(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;
            _selectedFriend = friend;
            _lastRenderedSignature = "";
            SetChatAreaVisible(true);
            UpdateChatHeader(friend);
            HighlightSelectedConversation();
            _ = RefreshConversationAsync(force: true);
        }

        private void HighlightSelectedConversation()
        {
            foreach (Control c in sidebar.Conversations.Controls)
            {
                var item = c as ConversationItemControl;
                if (item == null || item.Friend == null) continue;
                item.SetSelected(_selectedFriend != null && string.Equals(item.Friend.Id, _selectedFriend.Id, StringComparison.OrdinalIgnoreCase));
            }
        }

        private void UpdateChatHeader(UserSearchResult friend)
        {
            if (friend == null)
            {
                chatHeaderControl.SetNoChat();
                return;
            }

            string name = !string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.DisplayName : (friend.Username ?? "Người dùng");
            string sub = !string.IsNullOrWhiteSpace(friend.Username) ? ("@" + friend.Username) : "Đang hoạt động";
            if (IsArchived(friend.Id)) sub += " • Đang lưu trữ";

            chatHeaderControl.SetChat(name, sub, null);

            if (!string.IsNullOrWhiteSpace(friend.AvatarUrl))
            {
                string friendId = friend.Id;
                _ = LoadChatAvatarAsync(friendId, friend.AvatarUrl);
            }
        }

        private async Task LoadChatAvatarAsync(string friendId, string avatarUrl)
        {
            try
            {
                var image = await SupabaseHomeService.LoadImageFromUrlAsync(avatarUrl);
                if (IsDisposed || image == null) return;
                if (_selectedFriend == null || !string.Equals(_selectedFriend.Id, friendId, StringComparison.OrdinalIgnoreCase)) return;

                string name = !string.IsNullOrWhiteSpace(_selectedFriend.DisplayName) ? _selectedFriend.DisplayName : (_selectedFriend.Username ?? "Người dùng");
                string sub = !string.IsNullOrWhiteSpace(_selectedFriend.Username) ? ("@" + _selectedFriend.Username) : "Đang hoạt động";
                if (IsArchived(_selectedFriend.Id)) sub += " • Đang lưu trữ";
                chatHeaderControl.SetChat(name, sub, image);
            }
            catch { }
        }

        private async void tmrRefresh_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken)) return;
            await RefreshConversationSilentlyAsync();
        }

        // Kiểm tra đoạn chat đang mở vẫn còn là đoạn chat đã bắt đầu tải hay không.
        // Dùng sau mỗi await để tránh trường hợp người dùng đã bỏ chọn / lưu trữ
        // mà kết quả tải cũ vẫn vẽ tin nhắn trở lại khung bên phải.
        private bool IsFriendStillSelected(string friendId)
        {
            return _selectedFriend != null
                && !string.IsNullOrWhiteSpace(friendId)
                && string.Equals(_selectedFriend.Id, friendId, StringComparison.OrdinalIgnoreCase);
        }

        private async Task RefreshConversationAsync(bool force)
        {
            UserSearchResult friend = _selectedFriend;
            if (friend == null)
            {
                ShowNoChatSelected();
                return;
            }

            if (_loadingMessages) return;
            _loadingMessages = true;
            string friendId = friend.Id;
            try
            {
                var messages = await SupabaseMessageService.GetConversationAsync(friendId);
                if (!IsFriendStillSelected(friendId)) return;

                RenderMessages(messages ?? new List<DirectMessageItem>(), force);
                await SupabaseMessageService.MarkConversationReadAsync(friendId);
                if (!IsFriendStillSelected(friendId)) return;

                if (messages != null && messages.Count > 0)
                {
                    var last = messages[messages.Count - 1];
                    string myId = SupabaseHomeService.GetCurrentUserId();
                    bool mine = string.Equals(last.SenderId, myId, StringComparison.OrdinalIgnoreCase);
                    _summaries[friendId] = new ConversationSummary
                    {
                        FriendId = friendId,
                        LastMessage = last.Content,
                        LastMessageAt = last.CreatedAt,
                        LastMessageIsMine = mine,
                        UnreadCount = 0
                    };
                    UpdateConversationPreview(friendId);
                }
            }
            catch (Exception ex)
            {
                if (IsFriendStillSelected(friendId))
                    ShowEmptyChatMessage("Không thể tải tin nhắn", ex.Message);
            }
            finally
            {
                _loadingMessages = false;
            }
        }

        private async Task RefreshConversationSilentlyAsync()
        {
            if (_loadingMessages || _loadingFriends) return;

            UserSearchResult friend = _selectedFriend;
            try
            {
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
                RenderConversationList(GetFilteredFriends());
                HighlightSelectedConversation();

                if (friend == null) return;

                var messages = await SupabaseMessageService.GetConversationAsync(friend.Id);
                if (!IsFriendStillSelected(friend.Id)) return;

                RenderMessages(messages ?? new List<DirectMessageItem>(), force: false);
                await SupabaseMessageService.MarkConversationReadAsync(friend.Id);
            }
            catch { }
        }

        private void UpdateConversationPreview(string friendId)
        {
            foreach (Control c in sidebar.Conversations.Controls)
            {
                var item = c as ConversationItemControl;
                if (item == null || item.Friend == null) continue;
                if (!string.Equals(item.Friend.Id, friendId, StringComparison.OrdinalIgnoreCase)) continue;
                _summaries.TryGetValue(friendId, out var summary);
                _ = item.BindAsync(item.Friend, summary);
                item.SetSelected(_selectedFriend != null && string.Equals(_selectedFriend.Id, friendId, StringComparison.OrdinalIgnoreCase));
            }
        }

        private void RenderMessages(List<DirectMessageItem> messages, bool force)
        {
            if (_selectedFriend == null)
            {
                ShowNoChatSelected();
                return;
            }

            SetChatAreaVisible(true);

            string signature = string.Join("|", messages.Select(m => (m.Id ?? "") + ":" + (m.IsRead ? "1" : "0")));
            if (!force && string.Equals(signature, _lastRenderedSignature, StringComparison.Ordinal))
                return;

            _lastRenderedSignature = signature;
            string currentUserId = SupabaseHomeService.GetCurrentUserId() ?? "";

            flpMessages.SuspendLayout();
            flpMessages.Controls.Clear();

            if (messages.Count == 0)
            {
                flpMessages.ResumeLayout();
                ShowEmptyChatMessage("Chưa có tin nhắn nào", "Hãy gửi lời chào 👋");
                return;
            }

            string lastDate = null;
            foreach (var msg in messages)
            {
                DateTime local = msg.CreatedAt == DateTime.MinValue ? DateTime.Now : (msg.CreatedAt.Kind == DateTimeKind.Utc ? msg.CreatedAt.ToLocalTime() : msg.CreatedAt);
                string dateKey = local.ToString("dd/MM/yyyy");
                if (!string.Equals(dateKey, lastDate, StringComparison.Ordinal))
                {
                    lastDate = dateKey;
                    var separator = new MessageDateSeparatorControl();
                    flpMessages.Controls.Add(separator);
                    separator.Width = GetMessageRowWidth();
                    separator.Bind(local);
                }

                bool isMine = string.Equals(msg.SenderId, currentUserId, StringComparison.OrdinalIgnoreCase);
                var bubble = new MessageBubbleControl();
                flpMessages.Controls.Add(bubble);
                bubble.Width = GetMessageRowWidth();
                bubble.Bind(msg, isMine);
            }

            flpMessages.ResumeLayout();
            emptyChatControl.Visible = false;
            flpMessages.Visible = true;
            ScrollMessagesToBottom();
        }

        private void ResizeMessageBubbles()
        {
            int rowWidth = GetMessageRowWidth();

            foreach (Control control in flpMessages.Controls)
            {
                var bubble = control as MessageBubbleControl;
                if (bubble != null)
                {
                    bubble.Width = rowWidth;
                    continue;
                }

                var separator = control as MessageDateSeparatorControl;
                if (separator != null)
                    separator.Width = rowWidth;
            }
        }

        private int GetMessageRowWidth()
        {
            int width = flpMessages.ClientSize.Width - flpMessages.Padding.Horizontal - 2;
            return Math.Max(200, width);
        }

        private void ScrollMessagesToBottom()
        {
            if (flpMessages.Controls.Count == 0) return;
            Control last = flpMessages.Controls[flpMessages.Controls.Count - 1];
            flpMessages.ScrollControlIntoView(last);
        }

        private void ShowNoChatSelected()
        {
            _lastRenderedSignature = "";

            // Xóa hẳn các bong bóng tin nhắn cũ để không còn sót lại khi chưa chọn chat.
            if (flpMessages.Controls.Count > 0)
                flpMessages.Controls.Clear();

            flpMessages.Visible = false;
            emptyChatControl.Visible = true;
            emptyChatControl.BringToFront();
            emptyChatControl.SetContent(
                "Đoạn chat của bạn",
                _friends.Count == 0
                    ? "Bạn chưa có bạn bè nào để nhắn tin. Hãy kết bạn để bắt đầu trò chuyện."
                    : "Chọn một đoạn chat để bắt đầu nhắn tin.");
            chatHeaderControl.SetNoChat();

            // Chưa chọn chat: ẩn header + ô nhập tin, chỉ còn màn hình trống ở giữa.
            SetChatAreaVisible(false);
        }

        private void ShowEmptyChatMessage(string title, string subtitle)
        {
            flpMessages.Visible = false;
            emptyChatControl.Visible = true;
            emptyChatControl.BringToFront();
            emptyChatControl.SetContent(title, subtitle);

            // Chỉ có nghĩa là "đoạn chat đang mở nhưng chưa có tin nhắn" khi đã chọn bạn.
            SetChatAreaVisible(_selectedFriend != null);
        }

        private async Task SendCurrentMessageAsync()
        {
            if (_selectedFriend == null)
            {
                MessageBox.Show("Hãy chọn một người bạn để nhắn tin.", "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string content = (composerControl.MessageText ?? "").Trim();
            if (string.IsNullOrWhiteSpace(content)) return;

            try
            {
                composerControl.SetSending(true);
                await SupabaseMessageService.SendMessageAsync(_selectedFriend.Id, content);
                composerControl.ClearMessage();
                _lastRenderedSignature = "";

                // Nếu đang lưu trữ mà gửi tin thì bỏ lưu trữ để đoạn chat hiện lại.
                _archivedFriendIds.Remove(_selectedFriend.Id);

                await RefreshConversationAsync(force: true);
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
                RenderConversationList(GetFilteredFriends());
                HighlightSelectedConversation();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi tin nhắn: " + ex.Message, "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                composerControl.SetSending(false);
                composerControl.FocusMessage();
            }
        }

        private async Task SendLikeAsync()
        {
            if (_selectedFriend == null) return;

            try
            {
                composerControl.SetSending(true);
                await SupabaseMessageService.SendMessageAsync(_selectedFriend.Id, "👍");
                _lastRenderedSignature = "";
                _archivedFriendIds.Remove(_selectedFriend.Id);

                await RefreshConversationAsync(force: true);
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
                RenderConversationList(GetFilteredFriends());
                HighlightSelectedConversation();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi tin nhắn: " + ex.Message, "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                composerControl.SetSending(false);
            }
        }

        private void ToggleArchiveMode()
        {
            _showArchived = !_showArchived;
            sidebar.SetArchiveMode(_showArchived);

            // Đổi giữa danh sách thường và danh sách lưu trữ thì đóng khung chat bên phải.
            _selectedFriend = null;
            _lastRenderedSignature = "";
            ShowNoChatSelected();

            RenderConversationList(GetFilteredFriends());
        }

        private void ShowChatMenu()
        {
            if (_selectedFriend == null) return;
            mnuArchive.Text = IsArchived(_selectedFriend.Id) ? "Bỏ lưu trữ đoạn chat" : "Lưu trữ đoạn chat";
            cmsChatMenu.Show(chatHeaderControl.MenuButton, new Point(0, chatHeaderControl.MenuButton.Height));
        }

        private void mnuArchive_Click(object sender, EventArgs e)
        {
            ToggleArchiveForFriend(_selectedFriend);
        }

        // Lưu trữ / bỏ lưu trữ một đoạn chat (gọi từ menu của từng dòng hoặc menu header).
        private void ToggleArchiveForFriend(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;

            string id = friend.Id;
            if (IsArchived(id)) _archivedFriendIds.Remove(id);
            else _archivedFriendIds.Add(id);

            // Lưu trữ / bỏ lưu trữ là đóng luôn khung chat bên phải, tránh việc
            // khung chat tự nhảy sang một đoạn chat khác chưa lưu trữ.
            _selectedFriend = null;
            _lastRenderedSignature = "";
            ShowNoChatSelected();

            RenderConversationList(GetFilteredFriends());
            HighlightSelectedConversation();
        }

        private void ShowComingSoon(string feature)
        {
            MessageBox.Show(feature + " sẽ sớm được hỗ trợ.", "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private async void mnuDelete_Click(object sender, EventArgs e)
        {
            await DeleteConversationAsync(_selectedFriend);
        }

        // Xóa toàn bộ đoạn chat với một người bạn (gọi từ menu của từng dòng hoặc menu header).
        private async Task DeleteConversationAsync(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;

            string name = !string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.DisplayName : (friend.Username ?? "người này");

            var confirm = MessageBox.Show(
                "Xóa toàn bộ đoạn chat với " + name + "?\nHành động này không thể hoàn tác.",
                "Xóa đoạn chat",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (confirm != DialogResult.Yes) return;

            try
            {
                chatHeaderControl.MenuButton.Enabled = false;
                await SupabaseMessageService.DeleteConversationAsync(friend.Id);
                _summaries.Remove(friend.Id);
                _archivedFriendIds.Remove(friend.Id);

                bool wasSelected = _selectedFriend != null && string.Equals(_selectedFriend.Id, friend.Id, StringComparison.OrdinalIgnoreCase);
                if (wasSelected)
                {
                    _selectedFriend = null;
                    _lastRenderedSignature = "";
                    ShowNoChatSelected();
                }

                RenderConversationList(GetFilteredFriends());
                HighlightSelectedConversation();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể xóa đoạn chat: " + ex.Message, "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                chatHeaderControl.MenuButton.Enabled = _selectedFriend != null;
            }
        }
    }
}

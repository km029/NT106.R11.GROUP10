using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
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
            SetChatAreaVisible(false);

            ApplyDpiLayout();
            this.Resize += (s, e) => ApplyDpiLayout();
        }

        // Sidebar cố định 380px trong Designer nhưng nội dung bên trong lại được
        // WinForms tự phóng to theo DPI (AutoScaleMode.Font).
        private void ApplyDpiLayout()
        {
            if (splitContainer == null || splitContainer.Width <= 0) return;

            float contentScale = 1f;
            try
            {
                if (sidebar != null && sidebar.AutoScaleDimensions.Height > 0)
                    contentScale = sidebar.CurrentAutoScaleDimensions.Height / sidebar.AutoScaleDimensions.Height;
            }
            catch { contentScale = 1f; }

            float scale = Math.Max(1f, contentScale);
            int baseWidth = 380;

            int maxWidth = splitContainer.Width - splitContainer.SplitterWidth - 420;
            if (maxWidth < 320) return;

            int scaledWidth = (int)Math.Round(baseWidth * scale);
            int target = Math.Max(baseWidth, Math.Min(scaledWidth, maxWidth));

            try
            {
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
            catch { }

            ResizeConversationItems();
        }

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

            tmrRefresh.Enabled = Visible;
            if (Visible)
            {
                ApplyDpiLayout();
                _ = RefreshDataAsync();
            }
        }

        private async Task LoadFriendsAsync()
        {
            if (_loadingFriends) return;

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
            {
                RenderConversationList(new List<UserSearchResult>());
                ClearSelectedConversation();
                return;
            }

            _loadingFriends = true;
            try
            {
                var friends = await SupabaseFriendService.GetFriendsAsync();
                _friends.Clear();
                _friends.AddRange((friends ?? new List<UserSearchResult>()).Where(f => f != null && !string.IsNullOrWhiteSpace(f.Id)));

                await SyncSummariesAndConversationsAsync();

                if (_selectedFriend == null)
                {
                    ClearSelectedConversation();
                    return;
                }

                var refreshed = _friends.FirstOrDefault(f => string.Equals(f.Id, _selectedFriend.Id, StringComparison.OrdinalIgnoreCase));
                if (refreshed != null)
                {
                    _selectedFriend = refreshed;
                    UpdateChatHeader(_selectedFriend);
                }
                else
                {
                    ClearSelectedConversation();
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

        private bool IsArchived(string friendId) =>
            !string.IsNullOrWhiteSpace(friendId) && _archivedFriendIds.Contains(friendId);

        private bool IsSelectedFriend(string friendId) =>
            _selectedFriend != null && !string.IsNullOrWhiteSpace(friendId) &&
            string.Equals(_selectedFriend.Id, friendId, StringComparison.OrdinalIgnoreCase);

        private string FormatFriendTitle(UserSearchResult friend) =>
            friend == null ? "Người dùng" : (!string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.DisplayName : (friend.Username ?? "Người dùng"));

        private string FormatFriendSubtitle(UserSearchResult friend)
        {
            if (friend == null) return "";
            string sub = !string.IsNullOrWhiteSpace(friend.Username) ? ("@" + friend.Username) : "Đang hoạt động";
            return IsArchived(friend.Id) ? sub + " • Đang lưu trữ" : sub;
        }

        private void ClearSelectedConversation()
        {
            _selectedFriend = null;
            _lastRenderedSignature = "";
            ShowNoChatSelected();
        }

        private void ForEachConversationItem(Action<ConversationItemControl> action)
        {
            foreach (Control c in sidebar.Conversations.Controls)
            {
                if (c is ConversationItemControl item)
                    action(item);
            }
        }

        private async Task SyncSummariesAndConversationsAsync()
        {
            _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
            RenderConversationList(GetFilteredFriends());
            HighlightSelectedConversation();
        }

        private List<UserSearchResult> GetFilteredFriends()
        {
            string q = (sidebar.SearchText ?? "").Trim();
            bool hasQuery = !string.IsNullOrWhiteSpace(q);
            string qLower = hasQuery ? q.ToLowerInvariant() : null;

            return _friends
                .Where(f =>
                {
                    bool inCurrentView = hasQuery || (_showArchived ? IsArchived(f.Id) : !IsArchived(f.Id));
                    if (!inCurrentView) return false;
                    if (!hasQuery) return true;

                    return ((f.DisplayName ?? "").ToLowerInvariant().Contains(qLower))
                        || ((f.Username ?? "").ToLowerInvariant().Contains(qLower))
                        || (_summaries.ContainsKey(f.Id) && ((_summaries[f.Id].LastMessage ?? "").ToLowerInvariant().Contains(qLower)));
                })
                .OrderByDescending(f => _summaries.ContainsKey(f.Id) ? _summaries[f.Id].LastMessageAt : DateTime.MinValue)
                .ThenBy(f => (f.DisplayName ?? f.Username ?? "").ToLowerInvariant())
                .ToList();
        }

        private void RefreshConversationFilter()
        {
            if (_loadingFriends || !this.IsHandleCreated) return;

            var filtered = GetFilteredFriends();
            RenderConversationList(filtered);
            HighlightSelectedConversation();

            string q = (sidebar.SearchText ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q))
            {
                sidebar.SetStatus("");
                return;
            }

            string status = filtered.Count == 0
                ? "Không tìm thấy đoạn chat nào phù hợp với \"" + q + "\"."
                : "Tìm thấy " + filtered.Count + " đoạn chat:";
            sidebar.SetStatus(status);

            if (filtered.Count == 0)
                sidebar.HideEmptyList();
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
                sidebar.HideEmptyList();

                string q = (sidebar.SearchText ?? "").Trim();
                string emptyText = !string.IsNullOrWhiteSpace(q)
                    ? "Không tìm thấy đoạn chat nào phù hợp với \"" + q + "\"."
                    : (_showArchived
                        ? "Chưa có đoạn chat nào được lưu trữ."
                        : "Không tìm thấy đoạn chat nào.");

                sidebar.SetStatus(emptyText);
                return;
            }
            sidebar.HideEmptyList();
            int itemWidth = Math.Max(240, flow.ClientSize.Width - 8);

            foreach (var friend in friends)
            {
                var item = new ConversationItemControl();
                item.SetSelected(IsSelectedFriend(friend.Id));
                item.SetArchived(IsArchived(friend.Id));

                UserSearchResult captured = friend;
                item.ConversationClicked += f => SelectFriend(f ?? captured);
                item.ArchiveRequested += f => ToggleArchiveForFriend(f ?? captured);
                item.DeleteRequested += f => { _ = DeleteConversationAsync(f ?? captured); };
                item.CallRequested += f => ShowComingSoon("Gọi điện thoại");
                item.VideoRequested += f => ShowComingSoon("Gọi video");

                flow.Controls.Add(item);
                item.Width = itemWidth;

                _summaries.TryGetValue(friend.Id, out var summary);
                _ = item.BindAsync(friend, summary);
            }

            flow.ResumeLayout();
        }

        private string BuildConversationListSignature(List<UserSearchResult> friends)
        {
            if (friends == null || friends.Count == 0) return "";

            var sb = new StringBuilder();
            foreach (var f in friends)
            {
                _summaries.TryGetValue(f.Id, out var s);
                sb.Append(f.Id).Append('|')
                  .Append(f.DisplayName).Append('|')
                  .Append(f.AvatarUrl).Append('|')
                  .Append(s?.LastMessage ?? "").Append('|')
                  .Append(s?.LastMessageAt.Ticks ?? 0).Append('|')
                  .Append(s?.UnreadCount ?? 0).Append('|')
                  .Append(s?.LastMessageIsMine == true ? 1 : 0)
                  .Append(';');
            }
            return sb.ToString();
        }

        private void ResizeConversationItems()
        {
            int itemWidth = Math.Max(240, sidebar.Conversations.ClientSize.Width - 8);
            ForEachConversationItem(item => item.Width = itemWidth);
        }

        private void HighlightSelectedConversation()
        {
            ForEachConversationItem(item =>
            {
                if (item.Friend != null)
                    item.SetSelected(IsSelectedFriend(item.Friend.Id));
            });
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

        private void UpdateChatHeader(UserSearchResult friend, Image avatar = null)
        {
            if (friend == null)
            {
                chatHeaderControl.SetNoChat();
                return;
            }

            chatHeaderControl.SetChat(FormatFriendTitle(friend), FormatFriendSubtitle(friend), avatar);
            if (avatar == null && !string.IsNullOrWhiteSpace(friend.AvatarUrl))
                _ = LoadChatAvatarAsync(friend.Id, friend.AvatarUrl);
        }

        private async Task LoadChatAvatarAsync(string friendId, string avatarUrl)
        {
            try
            {
                var image = await SupabaseHomeService.LoadImageFromUrlAsync(avatarUrl);
                if (!IsDisposed && image != null && IsSelectedFriend(friendId))
                    UpdateChatHeader(_selectedFriend, image);
            }
            catch { }
        }

        private async void tmrRefresh_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken)) return;
            await RefreshConversationSilentlyAsync();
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
                if (!IsSelectedFriend(friendId)) return;

                RenderMessages(messages ?? new List<DirectMessageItem>(), force);
                await SupabaseMessageService.MarkConversationReadAsync(friendId);
                if (!IsSelectedFriend(friendId)) return;

                if (messages != null && messages.Count > 0)
                {
                    var last = messages[messages.Count - 1];
                    string myId = SupabaseHomeService.GetCurrentUserId();
                    _summaries[friendId] = new ConversationSummary
                    {
                        FriendId = friendId,
                        LastMessage = last.Content,
                        LastMessageAt = last.CreatedAt,
                        LastMessageIsMine = string.Equals(last.SenderId, myId, StringComparison.OrdinalIgnoreCase),
                        UnreadCount = 0
                    };
                    UpdateConversationPreview(friendId);
                }
            }
            catch (Exception ex)
            {
                if (IsSelectedFriend(friendId))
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
                await SyncSummariesAndConversationsAsync();
                if (friend == null) return;

                var messages = await SupabaseMessageService.GetConversationAsync(friend.Id);
                if (!IsSelectedFriend(friend.Id)) return;

                RenderMessages(messages ?? new List<DirectMessageItem>(), force: false);
                await SupabaseMessageService.MarkConversationReadAsync(friend.Id);
            }
            catch { }
        }

        private void UpdateConversationPreview(string friendId)
        {
            ForEachConversationItem(item =>
            {
                if (item.Friend == null || !string.Equals(item.Friend.Id, friendId, StringComparison.OrdinalIgnoreCase))
                    return;

                _summaries.TryGetValue(friendId, out var summary);
                _ = item.BindAsync(item.Friend, summary);
                item.SetSelected(IsSelectedFriend(friendId));
            });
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

            int rowWidth = GetMessageRowWidth();
            string lastDate = null;

            foreach (var msg in messages)
            {
                DateTime local = msg.CreatedAt == DateTime.MinValue
                    ? DateTime.Now
                    : (msg.CreatedAt.Kind == DateTimeKind.Utc ? msg.CreatedAt.ToLocalTime() : msg.CreatedAt);

                string dateKey = local.ToString("dd/MM/yyyy");
                if (!string.Equals(dateKey, lastDate, StringComparison.Ordinal))
                {
                    lastDate = dateKey;
                    var separator = new MessageDateSeparatorControl { Width = rowWidth };
                    flpMessages.Controls.Add(separator);
                    separator.Bind(local);
                }

                bool isMine = string.Equals(msg.SenderId, currentUserId, StringComparison.OrdinalIgnoreCase);
                var bubble = new MessageBubbleControl { Width = rowWidth };
                flpMessages.Controls.Add(bubble);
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
                if (control is MessageBubbleControl || control is MessageDateSeparatorControl)
                    control.Width = rowWidth;
            }
        }

        private int GetMessageRowWidth() =>
            Math.Max(200, flpMessages.ClientSize.Width - flpMessages.Padding.Horizontal - 2);

        private void ScrollMessagesToBottom()
        {
            if (flpMessages.Controls.Count > 0)
                flpMessages.ScrollControlIntoView(flpMessages.Controls[flpMessages.Controls.Count - 1]);
        }

        private void ShowNoChatSelected()
        {
            _lastRenderedSignature = "";
            if (flpMessages.Controls.Count > 0)
                flpMessages.Controls.Clear();

            ShowEmptyChatMessage(
                "Đoạn chat của bạn",
                _friends.Count == 0
                    ? "Bạn chưa có bạn bè nào để nhắn tin. Hãy kết bạn để bắt đầu trò chuyện."
                    : "Chọn một đoạn chat để bắt đầu nhắn tin.");
            chatHeaderControl.SetNoChat();
            SetChatAreaVisible(false);
        }

        private void ShowEmptyChatMessage(string title, string subtitle)
        {
            flpMessages.Visible = false;
            emptyChatControl.Visible = true;
            emptyChatControl.BringToFront();
            emptyChatControl.SetContent(title, subtitle);
            SetChatAreaVisible(_selectedFriend != null);
        }

        private async Task SendMessageCoreAsync(string content, bool clearComposer, bool focusAfterSend)
        {
            if (_selectedFriend == null)
            {
                MessageBox.Show("Hãy chọn một người bạn để nhắn tin.", "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (string.IsNullOrWhiteSpace(content)) return;

            try
            {
                composerControl.SetSending(true);
                await SupabaseMessageService.SendMessageAsync(_selectedFriend.Id, content);

                if (clearComposer)
                    composerControl.ClearMessage();

                _lastRenderedSignature = "";
                _archivedFriendIds.Remove(_selectedFriend.Id);

                await RefreshConversationAsync(force: true);
                await SyncSummariesAndConversationsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi tin nhắn: " + ex.Message, "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                composerControl.SetSending(false);
                if (focusAfterSend)
                    composerControl.FocusMessage();
            }
        }

        private Task SendCurrentMessageAsync() =>
            SendMessageCoreAsync((composerControl.MessageText ?? "").Trim(), clearComposer: true, focusAfterSend: true);

        private Task SendLikeAsync() =>
            SendMessageCoreAsync("👍", clearComposer: false, focusAfterSend: false);

        private void ToggleArchiveMode()
        {
            _showArchived = !_showArchived;
            sidebar.SetArchiveMode(_showArchived);
            ClearSelectedConversation();
            RenderConversationList(GetFilteredFriends());
        }

        private void ShowChatMenu()
        {
            if (_selectedFriend == null) return;
            mnuArchive.Text = IsArchived(_selectedFriend.Id) ? "Bỏ lưu trữ đoạn chat" : "Lưu trữ đoạn chat";
            cmsChatMenu.Show(chatHeaderControl.MenuButton, new Point(0, chatHeaderControl.MenuButton.Height));
        }

        private void mnuArchive_Click(object sender, EventArgs e) => ToggleArchiveForFriend(_selectedFriend);

        private void ToggleArchiveForFriend(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;

            if (!(_archivedFriendIds.Remove(friend.Id)))
                _archivedFriendIds.Add(friend.Id);

            ClearSelectedConversation();
            RenderConversationList(GetFilteredFriends());
            HighlightSelectedConversation();
        }

        private void ShowComingSoon(string feature) =>
            MessageBox.Show(feature + " sẽ sớm được hỗ trợ.", "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Information);

        private async void mnuDelete_Click(object sender, EventArgs e) => await DeleteConversationAsync(_selectedFriend);

        private async Task DeleteConversationAsync(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;

            var confirm = MessageBox.Show(
                "Xóa toàn bộ đoạn chat với " + FormatFriendTitle(friend) + "?\nHành động này không thể hoàn tác.",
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

                if (IsSelectedFriend(friend.Id))
                    ClearSelectedConversation();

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
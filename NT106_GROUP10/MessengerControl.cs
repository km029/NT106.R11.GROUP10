using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Màn hình tin nhắn 1-1 kiểu Messenger/Facebook (UserControl).
    public partial class MessengerControl : UserControl
    {
        private readonly List<UserSearchResult> _friends = new List<UserSearchResult>();
        private Dictionary<string, ConversationSummary> _summaries = new Dictionary<string, ConversationSummary>(StringComparer.OrdinalIgnoreCase);
        private UserSearchResult _selectedFriend;
        private bool _loadingFriends;
        private bool _loadingMessages;
        private string _lastRenderedSignature = "";
        private const string SearchPlaceholder = "Tìm kiếm trên Messenger";

        private Panel _pnlMessagePill;

        public MessengerControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            BuildComposerPill();
            ApplyMessengerStyle();

            flpConversations.FlowDirection = FlowDirection.TopDown;
            flpConversations.WrapContents = false;
            flpConversations.AutoScroll = true;

            flpMessages.FlowDirection = FlowDirection.TopDown;
            flpMessages.WrapContents = false;
            flpMessages.AutoScroll = true;
            flpMessages.SizeChanged += (s, e) => ResizeMessageBubbles();
            flpConversations.SizeChanged += (s, e) => ResizeConversationItems();

            pnlSearch.SizeChanged += (s, e) => ApplyRoundedRegion(pnlSearch, 18, ColorTranslator.FromHtml("#F0F2F5"));
            pnlComposer.SizeChanged += (s, e) => LayoutComposerControls();

            UpdateChatHeader(null);
        }

        private void BuildComposerPill()
        {
            if (_pnlMessagePill != null) return;

            _pnlMessagePill = new Panel
            {
                BackColor = ColorTranslator.FromHtml("#F0F2F5"),
                Cursor = Cursors.IBeam
            };

            pnlComposer.Controls.Remove(txtMessage);
            txtMessage.Parent = _pnlMessagePill;
            txtMessage.Dock = DockStyle.None;
            txtMessage.Multiline = false;
            txtMessage.AutoSize = false;
            txtMessage.BorderStyle = BorderStyle.None;
            txtMessage.BackColor = ColorTranslator.FromHtml("#F0F2F5");
            txtMessage.ForeColor = ColorTranslator.FromHtml("#050505");
            txtMessage.Font = new Font("Segoe UI", 10.5F);

            _pnlMessagePill.Click += (s, e) => txtMessage.Focus();
            _pnlMessagePill.Controls.Add(txtMessage);
            pnlComposer.Controls.Add(_pnlMessagePill);
            LayoutComposerControls();
        }

        private void LayoutComposerControls()
        {
            if (pnlComposer == null || _pnlMessagePill == null) return;

            int padX = 16;
            int gap = 8;
            int sendW = 78;
            int likeW = 38;
            int boxH = 44;
            int topY = Math.Max(10, (pnlComposer.Height - boxH) / 2);

            btnSend.Size = new Size(sendW, boxH);
            btnSend.Location = new Point(Math.Max(padX, pnlComposer.Width - padX - sendW), topY);

            btnLike.Size = new Size(likeW, boxH);
            btnLike.Location = new Point(Math.Max(padX, btnSend.Left - gap - likeW), topY);

            int pillW = Math.Max(120, btnLike.Left - gap - padX);
            _pnlMessagePill.Size = new Size(pillW, boxH);
            _pnlMessagePill.Location = new Point(padX, topY);

            txtMessage.Location = new Point(16, 10);
            txtMessage.Size = new Size(Math.Max(60, pillW - 32), 24);

            ApplyRoundedRegion(_pnlMessagePill, 20, ColorTranslator.FromHtml("#F0F2F5"));
            ApplyRoundedRegion(btnSend, 10, ColorTranslator.FromHtml("#0084FF"));
            ApplyRoundedRegion(btnLike, 20, ColorTranslator.FromHtml("#F0F2F5"));
        }

        private void ApplyMessengerStyle()
        {
            Color surfaceBg = ColorTranslator.FromHtml("#F4F6F9");
            Color pillBg = ColorTranslator.FromHtml("#F0F2F5");
            Color messengerBlue = ColorTranslator.FromHtml("#0084FF");

            this.BackColor = surfaceBg;
            pnlRoot.BackColor = surfaceBg;
            pnlLeft.BackColor = Color.White;
            pnlRight.BackColor = Color.White;
            pnlLeftHeader.BackColor = Color.White;
            pnlSearch.BackColor = pillBg;
            pnlChatHeader.BackColor = Color.White;
            pnlComposer.BackColor = Color.White;
            flpConversations.BackColor = Color.White;
            flpMessages.BackColor = Color.White;
            pnlEmptyChat.BackColor = surfaceBg;

            UiHelper.StyleCircularAvatar(picChatAvatar);

            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.BackColor = pillBg;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Text = SearchPlaceholder;
            txtSearch.ForeColor = ColorTranslator.FromHtml("#65676B");

            txtMessage.Text = "";

            btnSend.FlatStyle = FlatStyle.Flat;
            btnSend.FlatAppearance.BorderSize = 0;
            btnSend.BackColor = messengerBlue;
            btnSend.ForeColor = Color.White;
            btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSend.Text = "Gửi";
            btnSend.Cursor = Cursors.Hand;

            btnLike.FlatStyle = FlatStyle.Flat;
            btnLike.FlatAppearance.BorderSize = 0;
            btnLike.BackColor = pillBg;
            btnLike.ForeColor = messengerBlue;
            btnLike.Font = new Font("Segoe UI", 11F);
            btnLike.Text = "👍";
            btnLike.Cursor = Cursors.Hand;

            ApplyRoundedRegion(pnlSearch, 18, pillBg);
            LayoutComposerControls();
        }

        private static void ApplyRoundedRegion(Control control, int radius, Color fillColor)
        {
            if (control == null || control.Width <= 2 || control.Height <= 2) return;
            try
            {
                control.BackColor = fillColor;
                int r = Math.Min(radius, Math.Min(control.Width / 2, control.Height / 2));
                int d = r * 2;
                var rect = new Rectangle(0, 0, control.Width, control.Height);
                using (var path = new GraphicsPath())
                {
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    control.Region = new Region(path);
                }
            }
            catch { }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ApplyRoundedRegion(pnlSearch, 18, ColorTranslator.FromHtml("#F0F2F5"));
            LayoutComposerControls();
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
            await RefreshDataAsync();
        }

        private async Task LoadFriendsAsync()
        {
            if (_loadingFriends) return;

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.IsNullOrWhiteSpace(currentUserId) || string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken))
            {
                RenderConversationList(new List<UserSearchResult>(), new Dictionary<string, ConversationSummary>());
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

                RenderConversationList(GetFilteredFriends(), _summaries);

                if (_selectedFriend == null && _friends.Count > 0)
                {
                    var best = _friends
                        .Select(f => new { F = f, S = _summaries.ContainsKey(f.Id) ? _summaries[f.Id] : null })
                        .OrderByDescending(x => x.S != null ? x.S.LastMessageAt : DateTime.MinValue)
                        .ThenBy(x => (x.F.DisplayName ?? x.F.Username ?? "").ToLowerInvariant())
                        .FirstOrDefault();
                    if (best != null) SelectFriend(best.F);
                }
                else if (_selectedFriend != null)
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
                RenderConversationList(new List<UserSearchResult>(), new Dictionary<string, ConversationSummary>());
                ShowEmptyChatMessage("Không thể tải danh sách chat: " + ex.Message);
            }
            finally
            {
                _loadingFriends = false;
            }
        }

        private List<UserSearchResult> GetFilteredFriends()
        {
            string q = (txtSearch.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(q) || string.Equals(q, SearchPlaceholder, StringComparison.Ordinal))
            {
                return _friends
                    .OrderByDescending(f => _summaries.ContainsKey(f.Id) ? _summaries[f.Id].LastMessageAt : DateTime.MinValue)
                    .ThenBy(f => (f.DisplayName ?? f.Username ?? "").ToLowerInvariant())
                    .ToList();
            }

            q = q.ToLowerInvariant();
            return _friends
                .Where(f => ((f.DisplayName ?? "").ToLowerInvariant().Contains(q)) || ((f.Username ?? "").ToLowerInvariant().Contains(q)))
                .OrderByDescending(f => _summaries.ContainsKey(f.Id) ? _summaries[f.Id].LastMessageAt : DateTime.MinValue)
                .ThenBy(f => (f.DisplayName ?? f.Username ?? "").ToLowerInvariant())
                .ToList();
        }

        private void RenderConversationList(List<UserSearchResult> friends, Dictionary<string, ConversationSummary> summaries)
        {
            flpConversations.SuspendLayout();
            flpConversations.Controls.Clear();

            if (friends == null || friends.Count == 0)
            {
                flpConversations.Controls.Add(new Label
                {
                    Text = "Không tìm thấy đoạn chat nào.",
                    AutoSize = false,
                    Width = Math.Max(200, flpConversations.ClientSize.Width - 10),
                    Height = 40,
                    TextAlign = ContentAlignment.MiddleLeft,
                    ForeColor = ColorTranslator.FromHtml("#65676B"),
                    Font = new Font("Segoe UI", 9.5F),
                    Padding = new Padding(8, 0, 0, 0)
                });
                flpConversations.ResumeLayout();
                return;
            }

            foreach (var friend in friends)
            {
                var item = new ConversationItemControl();
                item.Width = Math.Max(280, flpConversations.ClientSize.Width - 25);
                item.SetSelected(_selectedFriend != null && string.Equals(_selectedFriend.Id, friend.Id, StringComparison.OrdinalIgnoreCase));
                UserSearchResult captured = friend;
                item.ConversationClicked += f => SelectFriend(f ?? captured);
                flpConversations.Controls.Add(item);

                summaries.TryGetValue(friend.Id, out var summary);
                _ = item.BindAsync(friend, summary);
            }

            flpConversations.ResumeLayout();
        }

        private void ResizeConversationItems()
        {
            foreach (Control c in flpConversations.Controls)
            {
                if (c is ConversationItemControl)
                    c.Width = Math.Max(280, flpConversations.ClientSize.Width - 25);
            }
        }

        private void SelectFriend(UserSearchResult friend)
        {
            if (friend == null || string.IsNullOrWhiteSpace(friend.Id)) return;
            _selectedFriend = friend;
            _lastRenderedSignature = "";
            UpdateChatHeader(friend);
            HighlightSelectedConversation();
            _ = RefreshConversationAsync(force: true);
        }

        private void HighlightSelectedConversation()
        {
            foreach (Control c in flpConversations.Controls)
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
                lblChatName.Text = "Chưa chọn chat";
                lblChatSub.Text = "Chọn một người để bắt đầu";
                picChatAvatar.Image = null;
                return;
            }

            lblChatName.Text = !string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.DisplayName : (friend.Username ?? "Người dùng");
            lblChatSub.Text = !string.IsNullOrWhiteSpace(friend.Username) ? ("@" + friend.Username) : "Đang hoạt động";

            picChatAvatar.Image = null;
            if (!string.IsNullOrWhiteSpace(friend.AvatarUrl))
            {
                _ = LoadChatAvatarAsync(friend.AvatarUrl);
            }
        }

        private async Task LoadChatAvatarAsync(string avatarUrl)
        {
            try
            {
                var image = await SupabaseHomeService.LoadImageFromUrlAsync(avatarUrl);
                if (IsDisposed || image == null) return;
                picChatAvatar.Image = image;
                UiHelper.StyleCircularAvatar(picChatAvatar);
            }
            catch
            {
            }
        }

        private async void tmrRefresh_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SupabaseAuthService.AccessToken)) return;
            await RefreshConversationSilentlyAsync();
        }

        private async Task RefreshConversationAsync(bool force)
        {
            if (_selectedFriend == null)
            {
                ShowNoChatSelected();
                return;
            }

            if (_loadingMessages) return;
            _loadingMessages = true;
            try
            {
                var messages = await SupabaseMessageService.GetConversationAsync(_selectedFriend.Id);
                RenderMessages(messages ?? new List<DirectMessageItem>(), force);
                await SupabaseMessageService.MarkConversationReadAsync(_selectedFriend.Id);

                if (messages != null && messages.Count > 0)
                {
                    var last = messages[messages.Count - 1];
                    string myId = SupabaseHomeService.GetCurrentUserId();
                    bool mine = string.Equals(last.SenderId, myId, StringComparison.OrdinalIgnoreCase);
                    _summaries[_selectedFriend.Id] = new ConversationSummary
                    {
                        FriendId = _selectedFriend.Id,
                        LastMessage = last.Content,
                        LastMessageAt = last.CreatedAt,
                        LastMessageIsMine = mine,
                        UnreadCount = 0
                    };
                    UpdateConversationPreview(_selectedFriend.Id);
                }
            }
            catch (Exception ex)
            {
                ShowEmptyChatMessage("Không thể tải tin nhắn: " + ex.Message);
            }
            finally
            {
                _loadingMessages = false;
            }
        }

        private async Task RefreshConversationSilentlyAsync()
        {
            if (_loadingMessages || _loadingFriends) return;

            try
            {
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
                UpdateAllConversationPreviews();

                if (_selectedFriend == null) return;

                var messages = await SupabaseMessageService.GetConversationAsync(_selectedFriend.Id);
                RenderMessages(messages ?? new List<DirectMessageItem>(), force: false);
                await SupabaseMessageService.MarkConversationReadAsync(_selectedFriend.Id);
            }
            catch
            {
            }
        }

        private void UpdateAllConversationPreviews()
        {
            RenderConversationList(GetFilteredFriends(), _summaries);
        }

        private void UpdateConversationPreview(string friendId)
        {
            foreach (Control c in flpConversations.Controls)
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
            string signature = string.Join("|", messages.Select(m => (m.Id ?? "") + ":" + (m.IsRead ? "1" : "0")));
            if (!force && string.Equals(signature, _lastRenderedSignature, StringComparison.Ordinal))
                return;

            _lastRenderedSignature = signature;
            string currentUserId = SupabaseHomeService.GetCurrentUserId() ?? "";
            int bubbleWidth = Math.Max(260, flpMessages.ClientSize.Width - 28);

            flpMessages.SuspendLayout();
            flpMessages.Controls.Clear();

            if (messages.Count == 0)
            {
                flpMessages.Controls.Add(new Label
                {
                    AutoSize = false,
                    Width = Math.Max(200, flpMessages.ClientSize.Width - 40),
                    Height = 60,
                    TextAlign = ContentAlignment.MiddleCenter,
                    ForeColor = ColorTranslator.FromHtml("#65676B"),
                    Font = new Font("Segoe UI", 10F),
                    Text = "Chưa có tin nhắn nào. Hãy gửi lời chào 👋",
                    Margin = new Padding(20, 40, 20, 0)
                });
            }
            else
            {
                string lastDate = null;
                foreach (var msg in messages)
                {
                    DateTime local = msg.CreatedAt == DateTime.MinValue ? DateTime.Now : (msg.CreatedAt.Kind == DateTimeKind.Utc ? msg.CreatedAt.ToLocalTime() : msg.CreatedAt);
                    string dateKey = local.ToString("dd/MM/yyyy");
                    if (!string.Equals(dateKey, lastDate, StringComparison.Ordinal))
                    {
                        lastDate = dateKey;
                        flpMessages.Controls.Add(CreateDateSeparator(local));
                    }

                    bool isMine = string.Equals(msg.SenderId, currentUserId, StringComparison.OrdinalIgnoreCase);
                    var bubble = new MessageBubbleControl();
                    bubble.Width = bubbleWidth;
                    bubble.Bind(msg, isMine);
                    flpMessages.Controls.Add(bubble);
                }
            }

            flpMessages.ResumeLayout();
            pnlEmptyChat.Visible = false;
            flpMessages.Visible = true;
            ScrollMessagesToBottom();
        }

        private Control CreateDateSeparator(DateTime local)
        {
            string label = local.Date == DateTime.Now.Date ? "Hôm nay" : local.ToString("dd/MM/yyyy HH:mm");
            var panel = new Panel
            {
                Width = Math.Max(200, flpMessages.ClientSize.Width - 40),
                Height = 28,
                Margin = new Padding(0, 6, 0, 6),
                BackColor = Color.White
            };
            var lbl = new Label
            {
                AutoSize = true,
                Text = label,
                ForeColor = ColorTranslator.FromHtml("#65676B"),
                Font = new Font("Segoe UI", 8.5F, FontStyle.Regular),
                BackColor = Color.White
            };
            panel.Controls.Add(lbl);
            panel.Resize += (s, e) =>
            {
                lbl.Left = Math.Max(0, (panel.ClientSize.Width - lbl.Width) / 2);
                lbl.Top = Math.Max(0, (panel.ClientSize.Height - lbl.Height) / 2);
            };
            lbl.Left = Math.Max(0, (panel.Width - 80) / 2);
            lbl.Top = 6;
            return panel;
        }

        private void ResizeMessageBubbles()
        {
            int bubbleWidth = Math.Max(260, flpMessages.ClientSize.Width - 28);
            foreach (Control control in flpMessages.Controls)
            {
                var bubble = control as MessageBubbleControl;
                if (bubble != null)
                    bubble.Width = bubbleWidth;
                else if (control is Panel p && control.Controls.Count == 1 && control.Controls[0] is Label)
                {
                    p.Width = Math.Max(200, flpMessages.ClientSize.Width - 40);
                    var lbl = (Label)control.Controls[0];
                    lbl.Left = Math.Max(0, (p.ClientSize.Width - lbl.Width) / 2);
                }
                else if (control is Label l)
                {
                    l.Width = Math.Max(200, flpMessages.ClientSize.Width - 40);
                }
            }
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
            flpMessages.Visible = false;
            pnlEmptyChat.Visible = true;
            lblEmptyChat.Text = _friends.Count == 0
                ? "Bạn chưa có bạn bè nào để nhắn tin.\nHãy kết bạn để bắt đầu trò chuyện."
                : "Chọn một đoạn chat để bắt đầu nhắn tin.";
            UpdateChatHeader(null);
        }

        private void ShowEmptyChatMessage(string message)
        {
            flpMessages.Visible = false;
            pnlEmptyChat.Visible = true;
            lblEmptyChat.Text = message;
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            await SendCurrentMessageAsync();
        }

        private async void btnLike_Click(object sender, EventArgs e)
        {
            if (_selectedFriend == null) return;
            string prev = txtMessage.Text;
            txtMessage.Text = "👍";
            await SendCurrentMessageAsync();
            if (string.IsNullOrWhiteSpace(txtMessage.Text)) txtMessage.Text = "";
            else txtMessage.Text = prev;
        }

        private async void txtMessage_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !e.Shift)
            {
                e.SuppressKeyPress = true;
                await SendCurrentMessageAsync();
            }
        }

        private async Task SendCurrentMessageAsync()
        {
            if (_selectedFriend == null)
            {
                MessageBox.Show("Hãy chọn một người bạn để nhắn tin.", "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string content = (txtMessage.Text ?? "").Trim();
            if (string.IsNullOrWhiteSpace(content)) return;

            try
            {
                btnSend.Enabled = false;
                await SupabaseMessageService.SendMessageAsync(_selectedFriend.Id, content);
                txtMessage.Clear();
                _lastRenderedSignature = "";
                await RefreshConversationAsync(force: true);
                _summaries = await SupabaseMessageService.GetConversationSummariesAsync();
                RenderConversationList(GetFilteredFriends(), _summaries);
                HighlightSelectedConversation();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể gửi tin nhắn: " + ex.Message, "Messenger", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                txtMessage.Focus();
            }
        }

        private void txtSearch_Enter(object sender, EventArgs e)
        {
            if (string.Equals(txtSearch.Text, SearchPlaceholder, StringComparison.Ordinal))
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = ColorTranslator.FromHtml("#050505");
            }
        }

        private void txtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = SearchPlaceholder;
                txtSearch.ForeColor = ColorTranslator.FromHtml("#65676B");
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            if (_loadingFriends) return;
            if (!this.IsHandleCreated) return;
            RenderConversationList(GetFilteredFriends(), _summaries);
            HighlightSelectedConversation();
        }
    }
}
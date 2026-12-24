using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Threading.Tasks;
namespace NT106_GROUP10
{
    public partial class MessengerControl : UserControl
    {
        private const string MEDIA_PACKET_PREFIX = "__MEDIA__|";

        private ChatBoxControl _activeChatBox;
        private bool _isSearching = false; // Cờ kiểm soát trạng thái tìm kiếm tránh trigger lặp
        private readonly System.Collections.Generic.Dictionary<string, ChatBoxControl> _chatBoxes
    = new System.Collections.Generic.Dictionary<string, ChatBoxControl>();

        private string _activeFriendId; // Lưu Id bạn bè đang mở khung chat
        private readonly System.Collections.Generic.Dictionary<string, ContactItemControl> _contactItems
            = new System.Collections.Generic.Dictionary<string, ContactItemControl>(); // Tra nhanh thẻ liên hệ theo friendId

        // Cờ cho phép MainForm nạp sẵn dữ liệu trước, tránh tự gọi trùng API trong MessengerControl_Load
        private bool _hasLoadedInitialData = false;
        internal bool DisableAutoLoad { get; set; }
        internal bool HasLoadedInitialData => _hasLoadedInitialData;

        // Báo ngược lại MainForm khi reload xong danh sách bạn bè để cập nhật cache chung (dùng cho Profile)
        internal event Action<System.Collections.Generic.List<UserSearchResult>> FriendsCacheUpdated;

        // Timer chống spawn khi tìm kiếm
        private Timer _searchDelayTimer;

        public MessengerControl()
        {
            InitializeComponent();
            SetupMessengerUI();

        }

        private void SetupMessengerUI()
        {
            // Lấy và gán thông tin người dùng hiện tại khi chạy ứng dụng
            if (UserSession.DisplayName != null && !string.IsNullOrEmpty(UserSession.DisplayName))
                lblDisplayname.Text = UserSession.DisplayName;

            if (UserSession.Username != null && !string.IsNullOrEmpty(UserSession.Username))
                lblUsername.Text = UserSession.Username.StartsWith("@")
                    ? UserSession.Username
                    : "@" + UserSession.Username;

            // Bo tròn thanh tìm kiếm hình viên thuốc
            ApplyRoundedRegion(pnlSearchBox, pnlSearchBox.Height / 2);
            pnlSearchBox.Resize += (s, e) => ApplyRoundedRegion(pnlSearchBox, pnlSearchBox.Height / 2);

            // Đảm bảo btnBack nằm phía trước và ẩn lúc đầu
            btnBack.Visible = false;
            btnBack.BringToFront();

            // Cấu hình nút quay lại (Back)
            btnBack.Text = "";
            btnBack.FlatStyle = FlatStyle.Flat;
            btnBack.FlatAppearance.BorderSize = 0;
            btnBack.FlatAppearance.MouseOverBackColor = Color.FromArgb(242, 242, 242);
            btnBack.FlatAppearance.MouseDownBackColor = Color.FromArgb(230, 230, 230);
            ApplyRoundedRegion(btnBack, btnBack.Width / 2);

            btnBack.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen pen = new Pen(Color.FromArgb(38, 38, 38), 2.2f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    int cx = btnBack.Width / 2;
                    int cy = btnBack.Height / 2;

                    e.Graphics.DrawLines(pen, new Point[]
                    {
                        new Point(cx + 3, cy - 7),
                        new Point(cx - 4, cy),
                        new Point(cx + 3, cy + 7)
                    });
                }
            };

            Action activateSearch = () =>
            {
                if (_isSearching) return;
                _isSearching = true;

                if (txtSearch.Text == "Search")
                {
                    txtSearch.Text = "";
                    txtSearch.ForeColor = Color.Black;
                }

                btnBack.Visible = true;
                btnBack.BringToFront();
                pnlSearchBox.Location = new Point(58, pnlSearchBox.Top);
                pnlSearchBox.Width = 272;
                txtSearch.Focus();
            };

            // Kích hoạt khi tab vào, click vào ô chữ hoặc click vào vùng nền thanh tìm kiếm
            txtSearch.Enter += (s, e) => activateSearch();
            txtSearch.Click += (s, e) => activateSearch();
            pnlSearchBox.Click += (s, e) => activateSearch();

            // Khởi tạo Timer 500ms giống SearchControl
            _searchDelayTimer = new Timer { Interval = 500 };
            _searchDelayTimer.Tick += (s, e) =>
            {
                _searchDelayTimer.Stop();
                FilterContacts(txtSearch.Text.Trim());
            };
            // Xử lý nút quay lại
            btnBack.Click += (s, e) =>
            {
                _searchDelayTimer.Stop(); //Hủy bộ đếm nếu người dùng bấm Back lúc đang chờ lọc
                // Chuyển Focus sang nhãn tiêu đề TRƯỚC để tránh WinForms tự focus ngược lại txtSearch
                lblDisplayname.Focus();

                btnBack.Visible = false;
                txtSearch.Text = "Search";
                txtSearch.ForeColor = Color.Gray;
                txtSearch.SelectionLength = 0; // Hủy bôi đen chữ

                pnlSearchBox.Location = new Point(20, pnlSearchBox.Top);
                pnlSearchBox.Width = 310;

                FilterContacts("");
                _isSearching = false;
            };

            // Đặt lại Timer 500ms mỗi khi gõ phím giống TxtSearch_TextChanged bên SearchControl
            txtSearch.TextChanged += (s, e) =>
            {
                if (!_isSearching || txtSearch.Text == "Search")
                    return;

                _searchDelayTimer.Stop();

                if (string.IsNullOrWhiteSpace(txtSearch.Text))
                {
                    FilterContacts(""); // Xóa trắng ô tìm thì hiện lại toàn bộ bạn bè ngay
                    return;
                }

                _searchDelayTimer.Start();
            };

            // Căn giữa cụm màn hình chờ mặc định
            if (pnlEmptyState != null && pnlEmptyCenter != null)
            {
                pnlEmptyState.Resize += (s, e) => CenterEmptyPanel();
                CenterEmptyPanel();
            }
        }

        private void CenterEmptyPanel()
        {
            pnlEmptyCenter.Left = (pnlEmptyState.Width - pnlEmptyCenter.Width) / 2;
            pnlEmptyCenter.Top = (pnlEmptyState.Height - pnlEmptyCenter.Height) / 2;
        }

        public void SetCurrentUsername(string username)
        {
            lblDisplayname.Text = username;
        }

        private void FilterContacts(string keyword)
        {
            string kw = keyword.ToLower().Trim();
            flpLienHe.SuspendLayout(); // Tạm ngưng vẽ giao diện để tránh giật lag khi lọc
            try
            {
                foreach (Control item in flpLienHe.Controls)
                {
                    if (string.IsNullOrEmpty(kw))
                    {
                        item.Visible = true;
                    }
                    else
                    {
                        string searchData = (item.Tag?.ToString() ?? item.Text ?? "").ToLower();
                        item.Visible = searchData.Contains(kw);
                    }
                }
            }
            finally
            {
                flpLienHe.ResumeLayout();
            }
        }

        public void ShowChatBox(ChatBoxControl chatBox)
        {
            _activeChatBox = chatBox;

            if (pnlEmptyState != null)
                pnlEmptyState.Visible = false;

            chatBox.Dock = DockStyle.Fill;
            if (!pnlNhanTin.Controls.Contains(chatBox))
                pnlNhanTin.Controls.Add(chatBox);

            chatBox.Visible = true;
            chatBox.BringToFront();
        }

        public static void ApplyRoundedRegion(Control ctrl, int radius)
        {
            if (ctrl == null || ctrl.Width <= 0 || ctrl.Height <= 0 || radius <= 0) return;
            try
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    int d = radius * 2;
                    if (d > ctrl.Width) d = ctrl.Width;
                    if (d > ctrl.Height) d = ctrl.Height;

                    path.AddArc(0, 0, d, d, 180, 90);
                    path.AddArc(ctrl.Width - d, 0, d, d, 270, 90);
                    path.AddArc(ctrl.Width - d, ctrl.Height - d, d, d, 0, 90);
                    path.AddArc(0, ctrl.Height - d, d, d, 90, 90);
                    path.CloseFigure();

                    Region oldRegion = ctrl.Region;
                    ctrl.Region = new Region(path);
                    oldRegion?.Dispose();
                }
            }
            catch { }
        }

        private void ShowLoadingContactsLabel()
        {
            if (flpLienHe.Controls.Count > 0) return;

            flpLienHe.Controls.Add(new Label
            {
                Text = "Đang tải danh sách liên hệ...",
                ForeColor = Color.Gray,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                AutoSize = false,
                Size = new Size(Math.Max(200, flpLienHe.ClientSize.Width - 32), 60),
                Margin = new Padding(16, 12, 16, 0),
                TextAlign = ContentAlignment.MiddleCenter
            });
        }

        //tự động lấy danh sách các liên hệ nhắn tin mới nhất xếp từ trên xuống, và các liên hệ là bạn bè xếp ở dưới nếu chưa có tin nhắn nào     
        private async void MessengerControl_Load(object sender, EventArgs e)
        {
            // Nếu MainForm tải trước dữ liệu thì bỏ qua lần tự gọi API này để tránh tải trùng
            if (DisableAutoLoad || _hasLoadedInitialData)
            {
                if (!_hasLoadedInitialData)
                    ShowLoadingContactsLabel();
                return;
            }

            try
            {
                var friendsTask = SupabaseFriendService.GetFriendsAsync();
                var latestTask = SupabaseChatService.GetLatestMessagesMapAsync();
                await Task.WhenAll(friendsTask, latestTask);

                var friends = friendsTask.Result ?? new System.Collections.Generic.List<UserSearchResult>();
                _hasLoadedInitialData = true;
                FriendsCacheUpdated?.Invoke(friends);
                await LoadFriendsAsync(friends, latestTask.Result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải danh sách bạn bè: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nhận dữ liệu đã được MainForm tải nền sẵn để hiển thị ngay khi mở tab Tin nhắn
        internal async Task ApplyInitialDataAsync(
            System.Collections.Generic.List<UserSearchResult> friends,
            System.Collections.Generic.Dictionary<string, ChatMessageItem> latestMap)
        {
            if (IsDisposed) return;

            _hasLoadedInitialData = true;
            await LoadFriendsAsync(friends ?? new System.Collections.Generic.List<UserSearchResult>(), latestMap);
        }

        // Đồng bộ danh sách liên hệ khi hủy kết bạn ở Profile (giữ nguyên preview tin nhắn hiện có, không gọi thêm API)
        internal void ApplyFriendsUpdate(System.Collections.Generic.List<UserSearchResult> friends)
        {
            if (IsDisposed) return;

            var safeFriends = friends ?? new System.Collections.Generic.List<UserSearchResult>();
            var validIds = new System.Collections.Generic.HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var f in safeFriends)
            {
                if (!string.IsNullOrWhiteSpace(f.Id))
                    validIds.Add(f.Id);
            }

            var bindTasks = new System.Collections.Generic.List<Task>();

            flpLienHe.SuspendLayout();
            try
            {
                for (int i = flpLienHe.Controls.Count - 1; i >= 0; i--)
                {
                    if (flpLienHe.Controls[i] is ContactItemControl existing)
                    {
                        if (string.IsNullOrWhiteSpace(existing.FriendUserId) || !validIds.Contains(existing.FriendUserId))
                        {
                            if (!string.IsNullOrWhiteSpace(existing.FriendUserId))
                                _contactItems.Remove(existing.FriendUserId);
                            flpLienHe.Controls.RemoveAt(i);
                            existing.Dispose();
                        }
                    }
                    else
                    {
                        Control other = flpLienHe.Controls[i];
                        flpLienHe.Controls.RemoveAt(i);
                        other.Dispose();
                    }
                }

                foreach (var friend in safeFriends)
                {
                    if (string.IsNullOrWhiteSpace(friend.Id) || _contactItems.ContainsKey(friend.Id))
                        continue;

                    var item = CreateContactItem(friend);
                    flpLienHe.Controls.Add(item);
                    _contactItems[friend.Id] = item;
                    bindTasks.Add(BindItemAsync(item, friend, "Nhấn để nhắn tin", null, false, false));
                }
            }
            finally
            {
                flpLienHe.ResumeLayout();
            }

            if (bindTasks.Count > 0)
                _ = Task.WhenAll(bindTasks);
            

            // Thu thập các khung chat không còn nằm trong danh sách bạn bè mới
            var removedChatIds = new System.Collections.Generic.List<string>();
            foreach (var key in _chatBoxes.Keys)
            {
                if (!validIds.Contains(key))
                    removedChatIds.Add(key);
            }

            // Đóng và Dispose các khung chat đó để giải phóng bộ nhớ và ngừng nghe sự kiện TCP
            foreach (var id in removedChatIds)
            {
                if (_chatBoxes.TryGetValue(id, out var box))
                {
                    if (box != null && !box.IsDisposed)
                    {
                        pnlNhanTin.Controls.Remove(box);
                        box.Dispose();
                    }
                    _chatBoxes.Remove(id);
                }

                // Nếu người dùng đang mở đúng khung chat với người vừa bị hủy kết bạn thì đưa về màn hình chờ
                if (string.Equals(_activeFriendId, id, StringComparison.OrdinalIgnoreCase))
                {
                    _activeFriendId = null;
                    _activeChatBox = null;
                    if (pnlEmptyState != null)
                    {
                        pnlEmptyState.Visible = true;
                        pnlEmptyState.BringToFront();
                    }
                }
            }
        }

        private ContactItemControl CreateContactItem(UserSearchResult friend)
        {
            var item = new ContactItemControl();
            item.Margin = new Padding(16, 2, 16, 2);
            item.Tag = $"{friend.DisplayName} @{friend.Username}";

            item.ItemClicked += async (clickedFriend) =>
            {
                foreach (Control c in flpLienHe.Controls)
                    if (c is ContactItemControl contact) contact.SetSelected(false);

                item.SetSelected(true);
                item.SetUnread(false); // Bấm vào đọc thì bỏ in đậm ngay
                await OpenChatWithFriendAsync(clickedFriend, item);
            };

            return item;
        }

        private static async Task BindItemAsync(
            ContactItemControl item,
            UserSearchResult friend,
            string preview,
            string timeAgo,
            bool hasLatest,
            bool isUnread)
        {
            if (item == null || item.IsDisposed) return;

            try
            {
                // Bật/tắt chữ đậm NGAY trước khi await tải ảnh để:
                // Người dùng thấy ngay tin chưa đọc mà không cần đợi ảnh đại diện tải xong
                // Nếu người dùng bấm đọc hoặc có tin TCP mới đến trong lúc đang tải ảnh,
                //    hàm này sẽ không ghi đè ngược lại trạng thái cũ sau khi await hoàn tất
                item.SetUnread(isUnread);

                if (hasLatest)
                    await item.BindAsync(friend, preview, timeAgo);
                else
                    await item.BindAsync(friend, preview);
            }
            catch
            {
                // Tránh 1 thẻ lỗi ảnh làm ngắt cả danh sách liên hệ
            }
        }

        // Lấy danh sách liên hệ bạn bè
        internal async Task LoadFriendsAsync(
    System.Collections.Generic.List<UserSearchResult> friends,
    System.Collections.Generic.Dictionary<string, ChatMessageItem> latestMap = null)
        {
            if (friends == null)
                friends = new System.Collections.Generic.List<UserSearchResult>();

            if (latestMap == null)
                latestMap = new System.Collections.Generic.Dictionary<string, ChatMessageItem>();

            string myId = SupabaseAuthService.CurrentUserId;

            // Sắp xếp: hội thoại có tin gần nhất lên đầu, bạn chưa nhắn tin xuống dưới
            var sortedFriends = new System.Collections.Generic.List<UserSearchResult>(friends);
            sortedFriends.Sort((a, b) =>
            {
                DateTime timeA = latestMap.TryGetValue(a.Id, out var mA) ? mA.CreatedAt : DateTime.MinValue;
                DateTime timeB = latestMap.TryGetValue(b.Id, out var mB) ? mB.CreatedAt : DateTime.MinValue;
                return timeB.CompareTo(timeA);
            });

            var bindTasks = new System.Collections.Generic.List<Task>();

            flpLienHe.SuspendLayout();
            try
            {
                // Giải phóng an toàn các thẻ cũ (và nhãn đang tải) trước khi dựng danh sách mới
                for (int i = flpLienHe.Controls.Count - 1; i >= 0; i--)
                {
                    Control old = flpLienHe.Controls[i];
                    flpLienHe.Controls.RemoveAt(i);
                    old.Dispose();
                }
                _contactItems.Clear();

                foreach (var friend in sortedFriends)
                {
                    var item = CreateContactItem(friend);
                    flpLienHe.Controls.Add(item);
                    _contactItems[friend.Id] = item;

                    if (latestMap.TryGetValue(friend.Id, out var lastMsg))
                    {
                        bool isMine = string.Equals(lastMsg.SenderId, myId, StringComparison.OrdinalIgnoreCase);
                        string rawPreview = FormatMessagePreview(lastMsg);
                        string preview = isMine ? "Bạn: " + rawPreview : rawPreview;
                        bool isUnread = !isMine && !lastMsg.IsSeen;
                        string timeAgo = FormatTimeAgo(lastMsg.CreatedAt);

                        bindTasks.Add(BindItemAsync(item, friend, preview, timeAgo, true, isUnread));
                    }
                    else
                    {
                        bindTasks.Add(BindItemAsync(item, friend, "Nhấn để nhắn tin", null, false, false));
                    }
                }
            }
            finally
            {
                flpLienHe.ResumeLayout();
            }

            // Sau khi danh sách đã dựng xong và vẽ ngay lên màn hình mới chờ tải song song toàn bộ avatar
            await Task.WhenAll(bindTasks);
        }

        // Chuyển tin nhắn ảnh/video sang dòng mô tả ngắn trên thẻ liên hệ
        private static string FormatMessagePreview(ChatMessageItem msg)
        {
            if (msg == null) return "";
            if (string.Equals(msg.MessageType, "image", StringComparison.OrdinalIgnoreCase))
                return "Đã gửi một ảnh";
            if (string.Equals(msg.MessageType, "video", StringComparison.OrdinalIgnoreCase))
                return "Đã gửi một video";
            if (string.Equals(msg.MessageType, "voice", StringComparison.OrdinalIgnoreCase))
                return "Đã gửi tin nhắn thoại";
            if (string.Equals(msg.MessageType, "missed_call", StringComparison.OrdinalIgnoreCase))
                return "Đã bỏ lỡ cuộc gọi";
            return msg.Content ?? "";
        }

        // Chuyển gói tin TCP __MEDIA__|... sang dòng mô tả ngắn để không lộ chuỗi kỹ thuật
        private static string FormatIncomingContentPreview(string rawContent)
        {
            if (string.IsNullOrEmpty(rawContent)) return "";
            if (rawContent.StartsWith(MEDIA_PACKET_PREFIX, StringComparison.Ordinal))
            {
                string[] parts = rawContent.Substring(MEDIA_PACKET_PREFIX.Length).Split('|');
                if (parts.Length >= 1)
                {
                    if (string.Equals(parts[0], "image", StringComparison.OrdinalIgnoreCase))
                        return "Đã gửi một ảnh";
                    if (string.Equals(parts[0], "video", StringComparison.OrdinalIgnoreCase))
                        return "Đã gửi một video";
                    if (string.Equals(parts[0], "voice", StringComparison.OrdinalIgnoreCase))
                        return "Đã gửi tin nhắn thoại";
                    if (string.Equals(parts[0], "missed_call", StringComparison.OrdinalIgnoreCase))
                        return "Đã bỏ lỡ cuộc gọi";
                }
            }
            return rawContent;
        }

        private string FormatTimeAgo(DateTime utcTime)
        {
            var diff = DateTime.UtcNow - utcTime.ToUniversalTime();
            if (diff.TotalMinutes < 1) return "Vừa xong";
            if (diff.TotalHours < 1) return $"{(int)diff.TotalMinutes} phút";
            if (diff.TotalDays < 1) return $"{(int)diff.TotalHours} giờ";
            if (diff.TotalDays < 7) return $"{(int)diff.TotalDays} ngày";
            return utcTime.ToLocalTime().ToString("dd/MM");
        }

        private async Task OpenChatWithFriendAsync(UserSearchResult friend, ContactItemControl item)
        {
            if (friend == null) return;
            // Nếu đang mở đúng người này rồi -> đảm bảo khung chat luôn hiện (ẩn màn hình chờ), bỏ in đậm và không reload
            if (string.Equals(_activeFriendId, friend.Id, StringComparison.OrdinalIgnoreCase)
                && _activeChatBox != null && !_activeChatBox.IsDisposed)
            {
                item.SetUnread(false);
                ShowChatBox(_activeChatBox);
                return;
            }
            _activeFriendId = friend.Id; // Ghi nhớ người đang mở chat
            bool isNewChatBox = false;

            if (!_chatBoxes.TryGetValue(friend.Id, out ChatBoxControl chatBox))
            {
                isNewChatBox = true;
                chatBox = new ChatBoxControl();
                bool isOnline = string.Equals(friend.Status, "online", StringComparison.OrdinalIgnoreCase);
                string displayName = string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.Username : friend.DisplayName;

                chatBox.SetReceiverInfo(
                    displayName,
                    friend.Username,
                    isOnline ? "● Đang hoạt động" : "● Ngoại tuyến",
                    isOnline,
                    item.AvatarImage
                );

                // Nối sự kiện gửi tin thành công -> cập nhật preview và đẩy lên đầu
                string friendId = friend.Id;
                chatBox.OnSendTextClicked += (sentText) => OnOutgoingMessageSent(friendId, sentText);

                // Nối sự kiện khi tin cuối đổi do gửi ảnh/video hoặc thu hồi -> cập nhật lại thẻ liên hệ
                chatBox.OnLastMessageChanged += (partnerId, preview, isMine, createdAt) =>
                    OnLastMessageUpdated(partnerId, preview, isMine, createdAt);

                _chatBoxes[friend.Id] = chatBox;
            }
            ShowChatBox(chatBox);

            // Chỉ tải lịch sử lần đầu tạo ChatBox; những lần sau chỉ đánh dấu đã xem
            if (isNewChatBox)
                await chatBox.OpenConversationAsync(friend.Id);
            else
                await chatBox.MarkCurrentAsSeenAsync();
        }
        public async Task MarkActiveChatAsSeenAsync()
        {
            // Tắt in đậm cho thẻ liên hệ đang mở khung chat
            if (!string.IsNullOrWhiteSpace(_activeFriendId) &&
                _contactItems.TryGetValue(_activeFriendId, out var item) &&
                !item.IsDisposed)
            {
                item.SetUnread(false);
            }

            if (_activeChatBox != null && !_activeChatBox.IsDisposed)
            {
                await _activeChatBox.MarkCurrentAsSeenAsync();
            }
        }
        // Sự kiện khi đang ở tab  tin nhắn và nhấn lại tab tin nhắn lần nữa 
        // Reload lại toàn bộ trang Tin nhắn và đưa khung chat về màn hình chờ ban đầu
        public async Task ReloadAllAsync()
        {
            _activeFriendId = null;
            _activeChatBox = null;

            // Gỡ và giải phóng các ChatBox cũ để không bị giữ bộ nhớ hay nghe trùng sự kiện TCP
            foreach (var box in _chatBoxes.Values)
            {
                if (box != null && !box.IsDisposed)
                {
                    pnlNhanTin.Controls.Remove(box);
                    box.Dispose();
                }
            }
            _chatBoxes.Clear();

            // Hiện lại màn hình chờ "Bắt đầu cuộc trò chuyện"
            if (pnlEmptyState != null)
            {
                pnlEmptyState.Visible = true;
                pnlEmptyState.BringToFront();
            }

            // Tải lại song song danh sách bạn bè và tin nhắn mới nhất
            try
            {
                var friendsTask = SupabaseFriendService.GetFriendsAsync();
                var latestTask = SupabaseChatService.GetLatestMessagesMapAsync();
                await Task.WhenAll(friendsTask, latestTask);

                var friends = friendsTask.Result ?? new System.Collections.Generic.List<UserSearchResult>();
                _hasLoadedInitialData = true;
                FriendsCacheUpdated?.Invoke(friends);
                await LoadFriendsAsync(friends, latestTask.Result);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải lại danh sách tin nhắn: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// Gọi khi NHẬN tin nhắn mới qua TCP: cập nhật preview, in đậm nếu chưa mở chat đó, đẩy lên đầu
        public void OnIncomingChatPacket(SocketPacket packet)
        {
            if (packet == null || string.IsNullOrWhiteSpace(packet.SenderId))
                return;

            if (this.IsDisposed || !this.IsHandleCreated)
                return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => OnIncomingChatPacket(packet)));
                return;
            }

            if (!_contactItems.TryGetValue(packet.SenderId, out var item) || item.IsDisposed)
                return;

            bool isCurrentlyOpen = this.Visible &&
                string.Equals(_activeFriendId, packet.SenderId, StringComparison.OrdinalIgnoreCase);

            item.SetLastMessage(FormatIncomingContentPreview(packet.Content), "Vừa xong");
            item.SetUnread(!isCurrentlyOpen);

            flpLienHe.SuspendLayout();
            flpLienHe.Controls.SetChildIndex(item, 0);
            flpLienHe.ResumeLayout();
        }

        /// Gọi khi CHÍNH MÌNH gửi tin thành công: cập nhật preview "Bạn: ...", bỏ in đậm, đẩy lên đầu
        public void OnOutgoingMessageSent(string receiverId, string content)
        {
            if (string.IsNullOrWhiteSpace(receiverId) || this.IsDisposed || !this.IsHandleCreated)
                return;

            if (!_contactItems.TryGetValue(receiverId, out var item) || item.IsDisposed)
                return;

            item.SetLastMessage("Bạn: " + content, "Vừa xong");
            item.SetUnread(false);

            flpLienHe.SuspendLayout();
            flpLienHe.Controls.SetChildIndex(item, 0);
            flpLienHe.ResumeLayout();
        }

        /// Cập nhật lại dòng tin nhắn cuối trên thẻ liên hệ khi thu hồi hoặc gửi ảnh/video
        private void OnLastMessageUpdated(string partnerId, string previewText, bool isMine, DateTime? createdAt)
        {
            if (string.IsNullOrWhiteSpace(partnerId) || this.IsDisposed || !this.IsHandleCreated)
                return;

            if (!_contactItems.TryGetValue(partnerId, out var item) || item.IsDisposed)
                return;

            if (string.IsNullOrEmpty(previewText) || !createdAt.HasValue)
            {
                // Nếu đã thu hồi hết sạch tin nhắn trong cuộc trò chuyện
                item.SetLastMessage("Nhấn để nhắn tin", "");
                item.SetUnread(false);
                return;
            }

            string display = isMine ? "Bạn: " + previewText : previewText;
            item.SetLastMessage(display, FormatTimeAgo(createdAt.Value));
        }


    }
}
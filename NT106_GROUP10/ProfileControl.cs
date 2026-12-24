using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ProfileControl : UserControl
    {
        private readonly Color blue = Color.FromArgb(48, 116, 235);
        private readonly Color dark = Color.FromArgb(35, 51, 75);
        private readonly Color muted = Color.FromArgb(100, 116, 139);
        private readonly Color lightBlue = Color.FromArgb(246, 249, 255);

        private string currentEmail = "";
        private string currentUID = "";
        private string currentDisplayName = "";
        private string currentUsername = "";
        private string currentBio = "";
        private string currentGender = "Không muốn tiết lộ";
        private Label lblBio;
        private EditProfileControl editControl;
        private CommentBoxControl _commentBox;
        private bool _isLoadingPosts = false;

        // Dùng chung cache danh sách bạn bè từ MainForm để tránh gọi lặp GetFriendsAsync()
        private readonly bool _useExternalFriendsCache;
        private bool _hasFriendsData = false;

        // Phát sinh khi bấm vào một người bạn để mở trang cá nhân của họ.
        internal event Action<UserSearchResult> FriendProfileRequested;
        // Phát sinh khi Profile tải/cập nhật lại danh sách bạn bè (ví dụ sau khi hủy kết bạn) để MainForm đồng bộ cache chung
        internal event Action<List<UserSearchResult>> FriendsCacheUpdated;
        // Phát sinh khi mở tab Bạn bè mà cache chung vẫn chưa có dữ liệu
        internal event Action FriendsRefreshRequested;

        public ProfileControl() : this(false)
        {
        }

        public ProfileControl(bool useExternalFriendsCache)
        {
            _useExternalFriendsCache = useExternalFriendsCache;
            InitializeComponent();

            SetupDesign();
            BindEvents();
            LoadCurrentUser();
            ShowPostsTab();
            this.ParentChanged += async (s, e) =>
            {
                if (this.Parent != null && !IsDisposed)
                {
                    await RefreshOwnPostsAsync();
                    if (!_useExternalFriendsCache)
                        await RefreshFriendsAsync();
                }

            };

            this.Resize += (s, e) =>
            {
                CenterCard();
                CenterCommentBox();
            };
            CenterCard();
        }
        private void BindEvents()
        {
            EditProfile.Click -= EditProfile_Click;
            EditProfile.Click += EditProfile_Click;

            ChangeAvatar.Click -= ChangeAvatar_Click;
            ChangeAvatar.Click += ChangeAvatar_Click;

        }

        // =========================
        // GIAO DIỆN
        // =========================

        private void SetupDesign()
        {
            this.BackColor = Color.FromArgb(244, 247, 252);

            Card.BackColor = Color.White;
            SetRounded(Card, 24);

            Avatar.Location = new Point(56, 32);
            Avatar.Size = new Size(128, 128);
            UiHelper.StyleCircularAvatar(Avatar);
            // căng hàng chữ tọa độ 212;
            int infoLeft = 212;


            lblAccountName.Location = new Point(infoLeft, 30);
            lblAccountName.Height = 44;
            lblAccountName.ForeColor = dark;
            lblAccountName.Font = new Font("Segoe UI", 22F, FontStyle.Bold);

            lblUserName.Location = new Point(infoLeft + 2, 76);
            lblUserName.Height = 26;
            lblUserName.ForeColor = muted;
            lblUserName.Font = new Font("Segoe UI", 11.5F, FontStyle.Regular);

            lblPostsCount.Location = new Point(infoLeft + 2, 110);
            lblPostsCount.AutoSize = true;
            lblPostsCount.ForeColor = blue;
            lblPostsCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            lblFriendsCount.Location = new Point(infoLeft + 115, 110);
            lblFriendsCount.AutoSize = true;
            lblFriendsCount.ForeColor = dark;
            lblFriendsCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            // Lấy bio, nếu bio trống thì ẩn
            lblBio = new Label
            {
                Name = "lblBio",
                AutoSize = false,
                Location = new Point(infoLeft + 2, 140),
                Size = new Size(580, 42),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.White,
                AutoEllipsis = true,
                Visible = false
            };
            Card.Controls.Add(lblBio);

            ChangeAvatar.BackColor = blue;
            ChangeAvatar.ForeColor = Color.White;
            ChangeAvatar.FlatStyle = FlatStyle.Flat;
            ChangeAvatar.FlatAppearance.BorderSize = 0;
            ChangeAvatar.Height = 38;
            SetRounded(ChangeAvatar, 12);

            EditProfile.BackColor = Color.FromArgb(235, 243, 255);
            EditProfile.ForeColor = blue;
            EditProfile.FlatStyle = FlatStyle.Flat;
            EditProfile.FlatAppearance.BorderSize = 0;
            EditProfile.Height = 38;
            SetRounded(EditProfile, 12);

            btnTabPost.FlatStyle = FlatStyle.Flat;
            btnTabFriends.FlatStyle = FlatStyle.Flat;
            btnTabPost.FlatAppearance.BorderSize = 0;
            btnTabFriends.FlatAppearance.BorderSize = 0;

            flpContent.AutoScroll = true;
            flpContent.WrapContents = false;
            flpContent.FlowDirection = FlowDirection.TopDown;
            flpContent.BackColor = Color.White;

            flpFriends.AutoScroll = true;
            flpFriends.WrapContents = false;
            flpFriends.FlowDirection = FlowDirection.TopDown;
            flpFriends.BackColor = Color.White;

            pnlIndicator.BackColor = blue;

            flpContent.Resize += (s, e) => CenterPostCards();
            flpFriends.Resize += (s, e) => ResizeFriendCards();
            // căng chỉnh chiều cao các nút nếu có tiểu sử và không có tiểu sử
            UpdateHeaderLayout();
        }

        // =========================
        // BO GÓC & CĂNG RỘNG CARD
        // =========================

        private void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = radius * 2;
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(control.Width - d, 0, d, d, 270, 90);
                path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
                path.AddArc(0, control.Height - d, d, d, 90, 90);
                path.CloseFigure();

                Region oldRegion = control.Region;
                control.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }

        private void SetRounded(Control control, int radius)
        {
            ApplyRoundedRegion(control, radius);
            control.Resize += (s, e) => ApplyRoundedRegion(control, radius);
        }

        // căng chỉnh giao diện phù hợp với tài khoản có tiểu sử và tài khoản không có tiểu sử
        private void UpdateHeaderLayout()
        {
            if (Card == null || lblBio == null) return;

            bool hasBio = !string.IsNullOrWhiteSpace(currentBio);
            lblBio.Visible = hasBio;

            // Nếu có tiểu sử thì đẩy 2 nút xuống Y = 192, không có thì kéo lên Y = 172 cho gọn
            int buttonsTop = hasBio ? 192 : 172;
            ChangeAvatar.Top = buttonsTop;
            EditProfile.Top = buttonsTop;

            int lineTop = buttonsTop + ChangeAvatar.Height + 18;
            linePhanCach.Top = lineTop;

            int tabTop = lineTop + 2;
            btnTabPost.Top = tabTop;
            btnTabFriends.Top = tabTop;

            pnlIndicator.Top = tabTop + btnTabPost.Height - 2;

            // Kéo khung danh sách bài viết / bạn bè khớp với phần diện tích còn lại của Card
            int contentTop = pnlIndicator.Bottom + 8;
            int contentHeight = Math.Max(200, Card.Height - contentTop - 16);

            flpContent.Top = contentTop;
            flpContent.Height = contentHeight;

            flpFriends.Top = contentTop;
            flpFriends.Height = contentHeight;
        }
        private void CenterCard()
        {
            if (Card == null)
                return;

            // 1. Căng rộng Card (chừa viền 24px hai bên, 12px trên dưới)
            int marginX = 24;
            int marginY = 12;
            Card.Left = marginX;
            Card.Top = marginY;
            Card.Width = Math.Max(660, this.ClientSize.Width - marginX * 2);
            Card.Height = Math.Max(550, this.ClientSize.Height - marginY * 2);
            // Co giãn chiều rộng tên, @username và tiểu sử theo độ rộng Card
            int infoWidth = Math.Max(320, Card.Width - 212 - 40);
            lblAccountName.Width = infoWidth;
            lblUserName.Width = infoWidth;
            if (lblBio != null)
                lblBio.Width = infoWidth;
            // 2. Tự động chia đều chiều rộng 2 nút (Đổi ảnh đại diện & Chỉnh sửa trang cá nhân)
            int innerPad = 40;
            int gap = 18;
            int btnWidth = (Card.Width - innerPad * 2 - gap) / 2;
            ChangeAvatar.Left = innerPad;
            ChangeAvatar.Width = btnWidth;
            EditProfile.Left = innerPad + btnWidth + gap;
            EditProfile.Width = btnWidth;
            // 3. Kéo dài đường phân cách & chia đôi đều 2 tab (Bài viết / Bạn bè)
            int tabMargin = 22;
            int fullTabWidth = Card.Width - tabMargin * 2;
            linePhanCach.Left = tabMargin;
            linePhanCach.Width = fullTabWidth;

            int halfTabWidth = fullTabWidth / 2;
            btnTabPost.Left = tabMargin;
            btnTabPost.Width = halfTabWidth;

            btnTabFriends.Left = tabMargin + halfTabWidth;
            btnTabFriends.Width = halfTabWidth;

            // Giữ thanh gạch chân xanh khớp với tab đang chọn
            pnlIndicator.Width = halfTabWidth;
            pnlIndicator.Left = flpFriends.Visible ? btnTabFriends.Left : btnTabPost.Left;
            UpdateHeaderLayout();

        }
        // =========================
        // BÀI VIẾT CỦA BẢN THÂN
        // =========================
        // Căn giữa ngang các thẻ bài viết PostCardControl trong flpContent
        private void CenterPostCards()
        {
            if (flpContent == null || flpContent.IsDisposed) return;

            int availWidth = flpContent.ClientSize.Width;
            foreach (Control ctrl in flpContent.Controls)
            {
                if (ctrl is PostCardControl)
                {
                    int left = Math.Max(6, (availWidth - ctrl.Width) / 2);
                    ctrl.Margin = new Padding(left, 6, 6, 14);
                }
                else if (ctrl is Label)
                {
                    ctrl.Width = Math.Max(200, availWidth - 20);
                }
            }
        }

        //Tải toàn bộ bài viết của chính mình vào flpContent bằng GetFeedAsync() có sẵn
        public async Task RefreshOwnPostsAsync()
        {
            if (string.IsNullOrWhiteSpace(currentUID) || _isLoadingPosts) return;
            _isLoadingPosts = true;

            try
            {
                List<PostItem> feed = await SupabaseHomeService.GetFeedAsync();
                if (IsDisposed) return;

                flpContent.SuspendLayout();
                try
                {
                    for (int i = flpContent.Controls.Count - 1; i >= 0; i--)
                    {
                        Control old = flpContent.Controls[i];
                        flpContent.Controls.RemoveAt(i);
                        old.Dispose();
                    }

                    string myId = currentUID.Trim();
                    List<PostItem> posts = feed
                        .Where(p => string.Equals((p.UserId ?? "").Trim(), myId, StringComparison.OrdinalIgnoreCase))
                        .OrderByDescending(p => p.CreatedAt)
                        .ToList();

                    lblPostsCount.Text = posts.Count + " bài viết";
                    lblFriendsCount.Left = lblPostsCount.Right + 24;

                    if (posts.Count == 0)
                    {
                        flpContent.Controls.Add(new Label
                        {
                            Text = "Bạn chưa đăng bài viết nào.",
                            ForeColor = muted,
                            Font = new Font("Segoe UI", 11f, FontStyle.Regular),
                            AutoSize = false,
                            Size = new Size(Math.Max(200, flpContent.ClientSize.Width - 20), 200),
                            TextAlign = ContentAlignment.MiddleCenter
                        });
                        return;
                    }

                    foreach (PostItem post in posts)
                    {
                        PostCardControl postCard = new PostCardControl();

                        // Xóa bài viết khỏi giao diện và cập nhật lại số lượng bài viết
                        postCard.PostRemoved += removedCard =>
                        {
                            flpContent.Controls.Remove(removedCard);
                            removedCard.Dispose();
                            lblPostsCount.Text = flpContent.Controls.OfType<PostCardControl>().Count() + " bài viết";
                            lblFriendsCount.Left = lblPostsCount.Right + 24;
                        };

                        // Mở hộp bình luận khi bấm bình luận trên bài viết
                        postCard.CommentClicked += async (postItem, syncCardUi) =>
                        {
                            await OpenCommentBoxAsync(postItem, syncCardUi);
                        };

                        flpContent.Controls.Add(postCard);
                        await postCard.BindAsync(post);
                    }

                    CenterPostCards();
                }
                finally
                {
                    flpContent.ResumeLayout(true);
                }
            }
            catch
            {
                if (!IsDisposed)
                {
                    lblPostsCount.Text = "0 bài viết";
                    lblFriendsCount.Left = lblPostsCount.Right + 24;
                }
            }
            finally
            {
                _isLoadingPosts = false;
            }
        }

        // Khởi tạo và mở hộp bình luận
        private async Task OpenCommentBoxAsync(PostItem post, Action onPostSynced)
        {
            if (_commentBox == null)
            {
                _commentBox = new CommentBoxControl { Visible = false };
                this.Controls.Add(_commentBox);
                _commentBox.BringToFront();
            }

            CenterCommentBox();
            await _commentBox.OpenAsync(post, onPostSynced);
        }

        // [THÊM MỚI] Căn giữa hộp bình luận trên màn hình
        private void CenterCommentBox()
        {
            if (_commentBox == null) return;

            _commentBox.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - _commentBox.Width) / 2),
                Math.Max(0, (this.ClientSize.Height - _commentBox.Height) / 2));
        }
        // =========================
        // DANH SÁCH BẠN BÈ
        // =========================

        // Nạp trực tiếp danh sách bạn bè từ cache chung ở MainForm (không gọi lại Supabase)
        internal void ApplyFriendsData(List<UserSearchResult> friends)
        {
            if (IsDisposed) return;

            List<UserSearchResult> safeList = friends ?? new List<UserSearchResult>();
            _hasFriendsData = true;
            lblFriendsCount.Text = safeList.Count + " bạn bè";
            lblFriendsCount.Left = lblPostsCount.Right + 24;
            RenderFriendCards(safeList);
        }

        public async Task RefreshFriendsAsync()
        {
            try
            {
                List<UserSearchResult> friends = await SupabaseFriendService.GetFriendsAsync();
                if (IsDisposed) return;

                _hasFriendsData = true;
                lblFriendsCount.Text = friends.Count + " bạn bè";
                lblFriendsCount.Left = lblPostsCount.Right + 24;
                RenderFriendCards(friends);
                FriendsCacheUpdated?.Invoke(friends);
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                {
                    flpFriends.Controls.Clear();
                    Label lblErr = new Label
                    {
                        Text = "Không thể tải danh sách bạn bè: " + ex.Message,
                        ForeColor = Color.IndianRed,
                        Font = new Font("Segoe UI", 10, FontStyle.Regular),
                        AutoSize = false,
                        Size = new Size(Math.Max(200, flpFriends.ClientSize.Width - 20), 60),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    flpFriends.Controls.Add(lblErr);
                }
            }
        }

        private void RenderFriendCards(List<UserSearchResult> friends)
        {
            flpFriends.SuspendLayout();
            try
            {
                // Xóa và Dispose ngược từ cuối về đầu để tránh bỏ sót control khi collection thay đổi
                for (int i = flpFriends.Controls.Count - 1; i >= 0; i--)
                {
                    Control old = flpFriends.Controls[i];
                    flpFriends.Controls.RemoveAt(i);
                    old.Dispose();
                }

                if (friends == null || friends.Count == 0)
                {
                    Label lblEmpty = new Label
                    {
                        Text = "Bạn chưa có người bạn nào. Hãy tìm kiếm và kết bạn thêm nhé!",
                        ForeColor = muted,
                        Font = new Font("Segoe UI", 10.5f, FontStyle.Regular),
                        AutoSize = false,
                        Size = new Size(Math.Max(200, flpFriends.ClientSize.Width - 20), 120),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    flpFriends.Controls.Add(lblEmpty);
                    return;
                }

                foreach (var friend in friends)
                {
                    flpFriends.Controls.Add(CreateFriendCard(friend));
                }
            }
            finally
            {
                flpFriends.ResumeLayout(true);
            }

            ResizeFriendCards();
        }

        private Panel CreateFriendCard(UserSearchResult friend)
        {
            int cardWidth = Math.Max(260, flpFriends.ClientSize.Width - 20);

            Panel card = new Panel
            {
                Width = cardWidth,
                Height = 84,
                Margin = new Padding(3, 4, 3, 4),
                BackColor = lightBlue,
                Cursor = Cursors.Hand
            };
            UiHelper.AddHoverEffect(card, lightBlue, Color.FromArgb(235, 243, 255));

            PictureBox picAvatar = new PictureBox
            {
                Size = new Size(52, 52),
                Location = new Point(16, 16)
            };
            UiHelper.StyleCircularAvatar(picAvatar);

            // Tải ảnh đại diện của bạn bè bất đồng bộ
            if (!string.IsNullOrWhiteSpace(friend.AvatarUrl))
            {
                _ = LoadFriendAvatarAsync(picAvatar, friend.AvatarUrl);
            }

            string display = string.IsNullOrWhiteSpace(friend.DisplayName)
                ? (friend.Username ?? "Người dùng")
                : friend.DisplayName;

            bool isOnline = string.Equals(friend.Status, "online", StringComparison.OrdinalIgnoreCase);

            Label lblName = new Label
            {
                Name = "lblFriendName",
                Text = display,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = dark,
                Location = new Point(82, 16),
                Size = new Size(cardWidth - 220, 26),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            Label lblSub = new Label
            {
                Name = "lblFriendSub",
                Text = $"@{friend.Username}  •  {(isOnline ? "● Đang hoạt động" : "○ Ngoại tuyến")}",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Regular),
                ForeColor = isOnline ? Color.FromArgb(22, 163, 74) : muted,
                Location = new Point(82, 44),
                Size = new Size(cardWidth - 220, 24),
                AutoEllipsis = true,
                Cursor = Cursors.Hand
            };

            // Bấm vào thẻ / avatar / tên để mở trang cá nhân bạn bè.
            EventHandler openProfile = (s, e) => FriendProfileRequested?.Invoke(friend);
            card.Click += openProfile;
            picAvatar.Click += openProfile;
            picAvatar.Cursor = Cursors.Hand;
            lblName.Click += openProfile;
            lblSub.Click += openProfile;

            Button btnUnfriend = new Button
            {
                Name = "btnUnfriend",
                Text = "Hủy kết bạn",
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                BackColor = Color.FromArgb(254, 226, 226),
                ForeColor = Color.FromArgb(220, 38, 38),
                FlatStyle = FlatStyle.Flat,
                Size = new Size(112, 36),
                Location = new Point(cardWidth - 128, 24),
                Cursor = Cursors.Hand
            };
            btnUnfriend.FlatAppearance.BorderSize = 0;
            SetRounded(btnUnfriend, 10);

            btnUnfriend.Click += async (s, e) =>
            {
                var confirm = MessageBox.Show(
                    $"Bạn có chắc chắn muốn hủy kết bạn với {display} không?",
                    "Xác nhận hủy kết bạn",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes) return;

                btnUnfriend.Enabled = false;
                btnUnfriend.Text = "Đang xử lý...";
                try
                {
                    await SupabaseFriendService.UnfriendAsync(friend.FriendshipId, friend.Id);
                    await RefreshFriendsAsync();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không thể hủy kết bạn:\n" + ex.Message, "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    if (!btnUnfriend.IsDisposed)
                    {
                        btnUnfriend.Enabled = true;
                        btnUnfriend.Text = "Hủy kết bạn";
                    }
                }
            };

            card.Controls.Add(picAvatar);
            card.Controls.Add(lblName);
            card.Controls.Add(lblSub);
            card.Controls.Add(btnUnfriend);

            SetRounded(card, 15);
            return card;
        }

        private async Task LoadFriendAvatarAsync(PictureBox pic, string avatarUrl)
        {
            Image img = await SupabaseAuthService.DownloadImageAsync(avatarUrl);
            if (img != null)
            {
                if (!pic.IsDisposed)
                {
                    Image old = pic.Image;
                    pic.Image = (Image)img.Clone();
                    old?.Dispose();
                    pic.Invalidate();
                }
                img.Dispose();
            }
        }

        private void ResizeFriendCards()
        {
            int newWidth = Math.Max(260, flpFriends.ClientSize.Width - 20);
            foreach (Control ctrl in flpFriends.Controls)
            {
                ctrl.Width = newWidth;
                if (ctrl is Panel card)
                {
                    foreach (Control child in card.Controls)
                    {
                        if (child.Name == "lblFriendName" || child.Name == "lblFriendSub")
                            child.Width = Math.Max(80, newWidth - 220);
                        else if (child.Name == "btnUnfriend")
                            child.Left = newWidth - 128;
                    }
                }
            }
        }

        // =========================
        // USER & CẬP NHẬT
        // =========================

        private async void LoadCurrentUser()
        {
            string email = UserSession.Email ?? "";
            string uid = UserSession.UserId ?? "";
            string displayName = UserSession.DisplayName ?? "";

            string username = !string.IsNullOrWhiteSpace(UserSession.Username)
                ? UserSession.Username
                : (!string.IsNullOrWhiteSpace(email) ? email.Split('@')[0] : "");

            if (string.IsNullOrWhiteSpace(displayName))
                displayName = username;

            string bio = UserSession.Bio ?? "";
            string gender = !string.IsNullOrWhiteSpace(UserSession.Gender)
                ? UserSession.Gender
                : "Không muốn tiết lộ";

            SetLoggedInUser(username, email, uid, displayName, 0, 0, bio, gender);

            // Tải ảnh đại diện của chính mình
            if (!string.IsNullOrWhiteSpace(UserSession.AvatarUrl))
            {
                Image downloaded = await SupabaseAuthService.DownloadImageAsync(UserSession.AvatarUrl);
                if (downloaded != null && !IsDisposed)
                {
                    using (downloaded)
                    {
                        SetAvatar(downloaded);
                    }
                }
            }

            // Tải danh sách bài viết và bạn bè thật từ Supabase (bỏ qua tải bạn bè nếu MainForm cấp cache chung)
            await RefreshOwnPostsAsync();
            if (!_useExternalFriendsCache)
                await RefreshFriendsAsync();
        }

        // Giữ khoảng cách cố định 24px giữa "X bài viết" và "Y bạn bè"
        private void UpdateCountsPosition(int postCount, int friendCount)
        {
            lblPostsCount.Text = postCount + " bài viết";
            lblFriendsCount.Text = friendCount + " bạn bè";
            lblFriendsCount.Left = lblPostsCount.Right + 24;
        }
        public void SetLoggedInUser(
            string username,
            string email,
            string uid,
            string displayName,
            int postCount,
            int friendCount,
            string bio = null,
            string gender = null)
        {
            currentUsername = username ?? "";
            currentEmail = email ?? "";
            currentUID = uid ?? "";
            currentDisplayName = displayName ?? "";
            if (bio != null) currentBio = bio;
            if (!string.IsNullOrWhiteSpace(gender)) currentGender = gender;

            lblAccountName.Text = currentDisplayName;
            lblUserName.Text = "@" + currentUsername.TrimStart('@');

            if (lblBio != null)
                lblBio.Text = currentBio.Trim();

            UpdateCountsPosition(postCount, friendCount);
            UpdateHeaderLayout();
        }

        public void SetProfileInfo(string username, string email, int postCount, int friendCount)
        {
            SetLoggedInUser(username, email, "UID_" + email, username, postCount, friendCount);
        }

        public void SetAvatar(Image image)
        {
            Image newImage = image == null ? null : (Image)image.Clone();
            Image oldImage = Avatar.Image;
            Avatar.Image = newImage;

            if (oldImage != null)
                oldImage.Dispose();

            Avatar.Invalidate();
        }

        private async void ChangeAvatar_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh đại diện";
                ofd.Filter = "Ảnh (*.jpg;*.jpeg;*.png;*.bmp;*.webp)|*.jpg;*.jpeg;*.png;*.bmp;*.webp";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ChangeAvatar.Enabled = false;
                    Cursor = Cursors.WaitCursor;
                    try
                    {
                        string publicUrl = await SupabaseAuthService.UploadAvatarAsync(ofd.FileName);
                        UserSession.AvatarUrl = publicUrl;

                        using (Image temp = Image.FromFile(ofd.FileName))
                        {
                            SetAvatar(temp);
                            await RefreshOwnPostsAsync();
                        }

                        MessageBox.Show("Đã cập nhật ảnh đại diện!", "Thành công",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể cập nhật ảnh đại diện:\n" + ex.Message, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        ChangeAvatar.Enabled = true;
                        Cursor = Cursors.Default;
                    }
                }
            }
        }

        private void EditProfile_Click(object sender, EventArgs e)
        {
            if (editControl == null)
            {
                editControl = new EditProfileControl();
                editControl.Dock = DockStyle.Fill;

                editControl.Cancelled += () => editControl.Visible = false;

                editControl.ProfileUpdated += async (newUser, newName, newBio, newGender) =>
                {
                    UserSession.Username = newUser;
                    UserSession.DisplayName = newName;
                    UserSession.Bio = newBio;
                    UserSession.Gender = newGender;

                    editControl.Visible = false;

                    SetLoggedInUser(
                        newUser,
                        currentEmail,
                        currentUID,
                        newName,
                        GetCurrentPostCount(),
                        GetCurrentFriendCount(),
                        newBio,
                        newGender);
                    await RefreshOwnPostsAsync();
                };

                Card.Controls.Add(editControl);
            }

            editControl.LoadData(currentUsername, currentDisplayName, currentBio, currentGender);
            editControl.Visible = true;
            editControl.BringToFront();
        }

        private int GetCurrentPostCount()
        {
            var parts = lblPostsCount.Text.Split(' ');
            return int.TryParse(parts[0], out int c) ? c : 0;
        }

        private int GetCurrentFriendCount()
        {
            var parts = lblFriendsCount.Text.Split(' ');
            return int.TryParse(parts[0], out int c) ? c : 0;
        }

        // =========================
        // TAB
        // =========================

        private void ShowPostsTab()
        {
            flpContent.Visible = true;
            flpFriends.Visible = false;

            pnlIndicator.Left = btnTabPost.Left;
            pnlIndicator.Width = btnTabPost.Width;

            btnTabPost.ForeColor = blue;
            btnTabFriends.ForeColor = muted;

            pnlIndicator.BringToFront();
        }
        private void btnPost_Click(object sender, EventArgs e)
        {
            ShowPostsTab();
        }
        private async void ShowFriendsTab()
        {
            flpContent.Visible = false;
            flpFriends.Visible = true;

            pnlIndicator.Left = btnTabFriends.Left;
            pnlIndicator.Width = btnTabFriends.Width;

            btnTabFriends.ForeColor = blue;
            btnTabPost.ForeColor = muted;

            pnlIndicator.BringToFront();

            // Khi dùng cache chung từ MainForm và đã có dữ liệu thì hiển thị ngay, khỏi gọi lại Supabase
            if (_useExternalFriendsCache)
            {
                if (!_hasFriendsData)
                    FriendsRefreshRequested?.Invoke();
                return;
            }

            await RefreshFriendsAsync();
        }

        private void btnTabFriends_Click(object sender, EventArgs e)
        {
            ShowFriendsTab();
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen pen = new Pen(Color.FromArgb(240, 243, 248), 1))
            {
                Rectangle rect = new Rectangle(0, 0, Card.Width - 1, Card.Height - 1);

                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = 26;
                    int d = r * 2;

                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);

                    path.CloseFigure();
                    e.Graphics.DrawPath(pen, path);
                }
            }
        }
    }
}
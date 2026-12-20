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

        // Phát sinh khi bấm vào một người bạn để mở trang cá nhân của họ.
        internal event Action<UserSearchResult> FriendProfileRequested;

        // Phát sinh khi bấm nút "← Quay lại".
        public event EventHandler BackRequested;

        public ProfileControl()
        {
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

            // Căn thẳng "Trang cá nhân" với Avatar bên dưới (x = 40)
            lblHeader.AutoSize = true;
            lblHeader.Location = new Point(40, 24);
            lblHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(15, 23, 42);

            // Avatar tròn chuẩn 128x128 đặt bên dưới hàng tiêu đề
            Avatar.Location = new Point(40, 78);
            Avatar.Size = new Size(128, 128);
            Avatar.SizeMode = PictureBoxSizeMode.Zoom;
            Avatar.BackColor = Color.FromArgb(226, 232, 240);
            MakeAvatarCircle();
            Avatar.Resize += (s, e) => MakeAvatarCircle();

            // Cột chữ thông tin (AutoSize = true để không bị cắt chữ ở DPI 150%)
            int infoLeft = 192;

            lblAccountName.AutoSize = true;
            lblAccountName.Location = new Point(infoLeft, 76);
            lblAccountName.ForeColor = Color.FromArgb(15, 23, 42);
            lblAccountName.Font = new Font("Segoe UI", 20F, FontStyle.Bold);

            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(infoLeft + 2, 122);
            lblUserName.ForeColor = Color.FromArgb(0, 149, 246);
            lblUserName.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);

            lblPostsCount.AutoSize = true;
            lblPostsCount.Location = new Point(infoLeft + 2, 152);
            lblPostsCount.ForeColor = blue;
            lblPostsCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            lblFriendsCount.AutoSize = true;
            lblFriendsCount.Location = new Point(infoLeft + 110, 152);
            lblFriendsCount.ForeColor = dark;
            lblFriendsCount.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            // Lấy bio, nếu bio trống thì ẩn
            lblBio = new Label
            {
                Name = "lblBio",
                AutoSize = false,
                Location = new Point(infoLeft + 2, 180),
                Size = new Size(420, 38),
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.FromArgb(71, 85, 105),
                BackColor = Color.White,
                AutoEllipsis = true,
                Visible = false
            };
            Card.Controls.Add(lblBio);

            // 2 nút rộng hơn để không bị cắt chữ ở DPI 150%
            ChangeAvatar.BackColor = blue;
            ChangeAvatar.ForeColor = Color.White;
            ChangeAvatar.FlatStyle = FlatStyle.Flat;
            ChangeAvatar.FlatAppearance.BorderSize = 0;
            ChangeAvatar.Size = new Size(185, 42);
            SetRounded(ChangeAvatar, 12);

            EditProfile.BackColor = Color.FromArgb(235, 243, 255);
            EditProfile.ForeColor = blue;
            EditProfile.FlatStyle = FlatStyle.Flat;
            EditProfile.FlatAppearance.BorderSize = 0;
            EditProfile.Size = new Size(195, 42);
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

            UpdateHeaderLayout();
        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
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

        private void MakeCircle(Control control)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            using (GraphicsPath path = new GraphicsPath())
            {
                path.AddEllipse(0, 0, control.Width, control.Height);

                Region oldRegion = control.Region;
                control.Region = new Region(path);

                if (oldRegion != null)
                    oldRegion.Dispose();
            }
        }

        private void MakeAvatarCircle()
        {
            MakeCircle(Avatar);
        }

        private void UpdateHeaderLayout()
        {
            if (Card == null || lblBio == null) return;

            bool hasBio = !string.IsNullOrWhiteSpace(currentBio);
            lblBio.Visible = hasBio;

            lblUserName.Top = lblAccountName.Bottom + 2;
            lblPostsCount.Top = lblUserName.Bottom + 6;
            lblFriendsCount.Top = lblPostsCount.Top;
            lblFriendsCount.Left = lblPostsCount.Right + 20;
            lblBio.Top = lblPostsCount.Bottom + 8;

            int lineTop = Math.Max(Avatar.Bottom, hasBio ? lblBio.Bottom : lblPostsCount.Bottom) + 18;
            linePhanCach.Top = lineTop;

            int tabTop = lineTop + 2;
            btnTabPost.Top = tabTop;
            btnTabFriends.Top = tabTop;
            pnlIndicator.Top = tabTop + btnTabPost.Height - 2;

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

            int marginX = 24;
            int marginY = 12;
            Card.Left = marginX;
            Card.Top = marginY;
            Card.Width = Math.Max(660, this.ClientSize.Width - marginX * 2);
            Card.Height = Math.Max(550, this.ClientSize.Height - marginY * 2);

            int rightPad = 32;
            EditProfile.Top = 82;
            EditProfile.Left = Card.Width - rightPad - EditProfile.Width;

            ChangeAvatar.Top = 82;
            ChangeAvatar.Left = EditProfile.Left - 12 - ChangeAvatar.Width;

            if (lblBio != null)
                lblBio.Width = Math.Max(220, ChangeAvatar.Left - lblBio.Left - 20);

            int tabMargin = 24;
            int fullTabWidth = Card.Width - tabMargin * 2;
            linePhanCach.Left = tabMargin;
            linePhanCach.Width = fullTabWidth;

            int halfTabWidth = fullTabWidth / 2;
            btnTabPost.Left = tabMargin;
            btnTabPost.Width = halfTabWidth;

            btnTabFriends.Left = tabMargin + halfTabWidth;
            btnTabFriends.Width = halfTabWidth;

            pnlIndicator.Width = halfTabWidth;
            pnlIndicator.Left = flpFriends.Visible ? btnTabFriends.Left : btnTabPost.Left;

            UpdateHeaderLayout();
        }

        // =========================
        // BÀI VIẾT CỦA BẢN THÂN
        // =========================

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
                    lblFriendsCount.Left = lblPostsCount.Right + 20;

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

                        postCard.PostRemoved += removedCard =>
                        {
                            flpContent.Controls.Remove(removedCard);
                            removedCard.Dispose();
                            lblPostsCount.Text = flpContent.Controls.OfType<PostCardControl>().Count() + " bài viết";
                            lblFriendsCount.Left = lblPostsCount.Right + 20;
                        };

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
                    lblPostsCount.Text = "0 bài viết";
            }
            finally
            {
                _isLoadingPosts = false;
            }
        }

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

        public async Task RefreshFriendsAsync()
        {
            try
            {
                List<UserSearchResult> friends = await SupabaseFriendService.GetFriendsAsync();
                if (IsDisposed) return;

                lblFriendsCount.Text = friends.Count + " bạn bè";
                lblFriendsCount.Left = lblPostsCount.Right + 20;
                RenderFriendCards(friends);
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
                foreach (Control old in flpFriends.Controls)
                    old.Dispose();
                flpFriends.Controls.Clear();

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
                Location = new Point(16, 16),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(226, 232, 240)
            };
            MakeCircle(picAvatar);
            picAvatar.Resize += (s, e) => MakeCircle(picAvatar);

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
                    MakeCircle(pic);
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

            await RefreshOwnPostsAsync();
            await RefreshFriendsAsync();
        }

        private void UpdateCountsPosition(int postCount, int friendCount)
        {
            lblPostsCount.Text = postCount + " bài viết";
            lblFriendsCount.Text = friendCount + " bạn bè";
            lblFriendsCount.Left = lblPostsCount.Right + 20;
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

            MakeAvatarCircle();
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
                    int d = 48;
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
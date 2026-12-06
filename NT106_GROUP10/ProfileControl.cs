using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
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

        private EditProfileControl editControl;

        // Phát sinh khi bấm vào một người bạn để mở trang cá nhân của họ.
        internal event Action<UserSearchResult> FriendProfileRequested;

        public ProfileControl()
        {
            InitializeComponent();

            SetupDesign();
            BindEvents();
            LoadCurrentUser();
            ShowInfoTab();
            this.ParentChanged += async (s, e) =>
            {
                if (this.Parent != null && !IsDisposed)
                    await RefreshFriendsAsync();
            };

            this.Resize += (s, e) => CenterCard();
            CenterCard();
        }
        private void BindEvents()
        {
            EditProfile.Click += EditProfile_Click;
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

            Avatar.SizeMode = PictureBoxSizeMode.Zoom;
            Avatar.BackColor = Color.FromArgb(226, 232, 240);
            MakeAvatarCircle();
            Avatar.Resize += (s, e) => MakeAvatarCircle();

            lblUsername.ForeColor = dark;
            lblUsername.Font = new Font("Segoe UI", 25, FontStyle.Bold);

            lblPostsCount.ForeColor = blue;
            lblFriendsCount.ForeColor = dark;

            ChangeAvatar.BackColor = blue;
            ChangeAvatar.ForeColor = Color.White;
            ChangeAvatar.FlatStyle = FlatStyle.Flat;
            ChangeAvatar.FlatAppearance.BorderSize = 0;
            SetRounded(ChangeAvatar, 12);

            EditProfile.BackColor = Color.FromArgb(235, 243, 255);
            EditProfile.ForeColor = blue;
            EditProfile.FlatStyle = FlatStyle.Flat;
            EditProfile.FlatAppearance.BorderSize = 0;
            SetRounded(EditProfile, 12);

            btnTabInfo.FlatStyle = FlatStyle.Flat;
            btnTabFriends.FlatStyle = FlatStyle.Flat;
            btnTabInfo.FlatAppearance.BorderSize = 0;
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

            flpContent.Resize += (s, e) => ResizeInfoCards();
            flpFriends.Resize += (s, e) => ResizeFriendCards();
        }

        // =========================
        // BO GÓC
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

        private void CenterCard()
        {
            if (Card == null)
                return;

            Card.Left = Math.Max(0, (ClientSize.Width - Card.Width) / 2);
            Card.Top = Math.Max(0, (ClientSize.Height - Card.Height) / 2);
        }

        // =========================
        // ICON
        // =========================

        private void DrawInfoIcon(object sender, PaintEventArgs e, string type)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (Pen p = new Pen(blue, 2.2f))
            {
                p.StartCap = LineCap.Round;
                p.EndCap = LineCap.Round;

                if (type == "email")
                {
                    g.DrawRectangle(p, 13, 17, 28, 21);
                    g.DrawLine(p, 13, 17, 27, 29);
                    g.DrawLine(p, 41, 17, 27, 29);
                }
                else if (type == "uid")
                {
                    g.DrawRectangle(p, 12, 12, 30, 32);
                    g.DrawEllipse(p, 17, 18, 9, 9);
                    g.DrawArc(p, 15, 28, 14, 10, 180, 180);
                    g.DrawLine(p, 31, 21, 37, 21);
                    g.DrawLine(p, 31, 27, 37, 27);
                    g.DrawLine(p, 31, 33, 37, 33);
                }
                else if (type == "name")
                {
                    g.DrawEllipse(p, 20, 10, 14, 14);
                    g.DrawArc(p, 12, 25, 30, 25, 180, 180);
                }
                else if (type == "account")
                {
                    using (Font f = new Font("Segoe UI", 23, FontStyle.Bold))
                    {
                        TextRenderer.DrawText(
                            g, "@", f,
                            new Rectangle(0, 0, 54, 54),
                            blue,
                            TextFormatFlags.HorizontalCenter |
                            TextFormatFlags.VerticalCenter);
                    }
                }
                else
                {
                    g.DrawEllipse(p, 18, 15, 18, 18);
                    g.DrawLine(p, 27, 35, 27, 42);
                }
            }
        }

        // =========================
        // TẠO THẺ THÔNG TIN
        // =========================

        private Panel CreateInfoCard(string icon, string title, string value)
        {
            Panel card = new Panel();
            card.Width = Math.Max(100, flpContent.ClientSize.Width - 20);
            card.Height = 92;
            card.Margin = new Padding(3, 4, 3, 4);
            card.BackColor = lightBlue;

            Panel iconPanel = new Panel();
            iconPanel.Size = new Size(54, 54);
            iconPanel.Location = new Point(18, 19);
            iconPanel.BackColor = Color.FromArgb(226, 237, 255);
            SetRounded(iconPanel, 14);
            iconPanel.Paint += (s, e) => DrawInfoIcon(s, e, icon);

            Label lblTitle = new Label();
            lblTitle.Text = title;
            lblTitle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            lblTitle.ForeColor = dark;
            lblTitle.Location = new Point(88, 14);
            lblTitle.Size = new Size(card.Width - 110, 27);

            Label lblValue = new Label();
            lblValue.Text = string.IsNullOrWhiteSpace(value) ? "Chưa cập nhật" : value;
            lblValue.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            lblValue.ForeColor = muted;
            lblValue.Location = new Point(88, 46);
            lblValue.Size = new Size(card.Width - 110, 28);
            lblValue.AutoEllipsis = true;

            card.Controls.Add(iconPanel);
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblValue);

            SetRounded(card, 15);
            return card;
        }

        private void ResizeInfoCards()
        {
            foreach (Control card in flpContent.Controls)
            {
                card.Width = Math.Max(100, flpContent.ClientSize.Width - 20);
                foreach (Control child in card.Controls)
                {
                    if (child is Label && child.Left == 88)
                        child.Width = card.Width - 110;
                }
            }
        }

        private void LoadInfoCards()
        {
            flpContent.SuspendLayout();
            try
            {
                flpContent.Controls.Clear();
                flpContent.Controls.Add(CreateInfoCard("email", "Email đăng nhập", currentEmail));
                flpContent.Controls.Add(CreateInfoCard("uid", "Mã định danh (UID)", currentUID));
                flpContent.Controls.Add(CreateInfoCard("name", "Tên hiển thị", currentDisplayName));
                flpContent.Controls.Add(CreateInfoCard("account", "Tên tài khoản", currentUsername));
                flpContent.Controls.Add(CreateInfoCard("bio", "Tiểu sử", currentBio));
                flpContent.Controls.Add(CreateInfoCard("gender", "Giới tính", currentGender));
            }
            finally
            {
                flpContent.ResumeLayout(true);
            }

            ResizeInfoCards();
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

            // Tải danh sách và số lượng bạn bè thật từ Supabase
            await RefreshFriendsAsync();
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

            lblUsername.Text = string.IsNullOrWhiteSpace(currentDisplayName)
                ? currentUsername
                : currentDisplayName;

            if (string.IsNullOrWhiteSpace(lblUsername.Text))
                lblUsername.Text = "Người dùng";

            lblAccountName.Text = string.IsNullOrWhiteSpace(currentUsername)
                ? "Chưa cập nhật"
                : currentUsername;

            lblPostsCount.Text = postCount + " bài viết";
            lblFriendsCount.Text = friendCount + " bạn bè";

            LoadInfoCards();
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

                editControl.ProfileUpdated += (newUser, newName, newBio, newGender) =>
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

        private void ShowInfoTab()
        {
            flpContent.Visible = true;
            flpFriends.Visible = false;

            pnlIndicator.Left = btnTabInfo.Left;
            pnlIndicator.Width = btnTabInfo.Width;

            btnTabInfo.ForeColor = blue;
            btnTabFriends.ForeColor = muted;

            pnlIndicator.BringToFront();
        }

        private void btnTabInfo_Click(object sender, EventArgs e)
        {
            ShowInfoTab();
        }

        private async void ShowFriendsTab()
        {
            flpContent.Visible = false;
            flpFriends.Visible = true;

            pnlIndicator.Left = btnTabFriends.Left;
            pnlIndicator.Width = btnTabFriends.Width;

            btnTabFriends.ForeColor = blue;
            btnTabInfo.ForeColor = muted;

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
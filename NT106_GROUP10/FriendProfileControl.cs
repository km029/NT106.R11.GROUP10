using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Trang cá nhân của một người bạn (hoặc một người dùng bất kỳ).
    // Toàn bộ giao diện được thiết kế trong FriendProfileControl.Designer.cs,
    // file này chỉ chứa phần xử lý dữ liệu và hành vi.
    public partial class FriendProfileControl : UserControl
    {
        private readonly Color blue = Color.FromArgb(48, 116, 235);
        private readonly Color dark = Color.FromArgb(35, 51, 75);
        private readonly Color muted = Color.FromArgb(100, 116, 139);

        private UserSearchResult _user;
        private bool _loadingPosts;
        private CommentBoxControl _commentBox;

        // Phát sinh khi người dùng bấm nút "Quay lại".
        internal event EventHandler BackRequested;

        // Phát sinh khi hủy kết bạn thành công để trang cá nhân cập nhật lại.
        internal event EventHandler FriendRemoved;

        public FriendProfileControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Trang trí bo góc / avatar tròn (chỉ áp dụng lúc chạy).
            UiHelper.StyleCard(card, 24, "#E5EAF3");
            UiHelper.StyleCircularAvatar(picAvatar);
            SetRounded(btnBack, 10);
            SetRounded(btnAction, 12);
        }

        // =========================
        // SỰ KIỆN GIAO DIỆN
        // =========================

        private void btnBack_Click(object sender, EventArgs e)
        {
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(Color.FromArgb(229, 234, 242), 1f))
                e.Graphics.DrawLine(pen, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
        }

        private void pnlHeader_Resize(object sender, EventArgs e)
        {
            ResizeHeader();
        }

        private void flpPosts_Resize(object sender, EventArgs e)
        {
            ResizePostCards();
        }

        private void FriendProfileControl_Resize(object sender, EventArgs e)
        {
            CenterCommentBox();
        }

        private void ResizeHeader()
        {
            if (pnlHeader == null || lblName == null) return;

            int infoWidth = Math.Max(80, pnlHeader.Width - 156 - 200);
            lblName.Width = infoWidth;
            lblUsername.Width = infoWidth;
            lblStatus.Width = infoWidth;
            lblStats.Width = infoWidth;
            lblBio.Width = Math.Max(120, pnlHeader.Width - 156 - 28);
            btnAction.Left = Math.Max(0, pnlHeader.Width - 164);
        }

        // =========================
        // DỮ LIỆU
        // =========================

        internal async Task LoadFriendAsync(UserSearchResult user)
        {
            _user = user;
            if (_user == null) return;

            BindHeader();

            await LoadAvatarAsync(_user.AvatarUrl);
            await LoadPostsAsync();
        }

        private void BindHeader()
        {
            if (_user == null || IsDisposed) return;

            string display = string.IsNullOrWhiteSpace(_user.DisplayName)
                ? (_user.Username ?? "Người dùng")
                : _user.DisplayName;

            string username = string.IsNullOrWhiteSpace(_user.Username)
                ? "nguoidung"
                : _user.Username;

            lblName.Text = display;
            lblUsername.Text = "@" + username;
            lblBio.Text = string.IsNullOrWhiteSpace(_user.Bio)
                ? "Chưa cập nhật tiểu sử."
                : _user.Bio;

            bool isOnline = string.Equals(_user.Status, "online", StringComparison.OrdinalIgnoreCase);
            lblStatus.Text = isOnline ? "● Đang hoạt động" : "○ Ngoại tuyến";
            lblStatus.ForeColor = isOnline ? Color.FromArgb(22, 163, 74) : muted;

            UpdateActionButton();
            UpdateStats(0);
        }

        private async Task LoadAvatarAsync(string avatarUrl)
        {
            if (string.IsNullOrWhiteSpace(avatarUrl) || IsDisposed) return;

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(avatarUrl);
            if (avatar == null || IsDisposed || picAvatar.IsDisposed) return;

            Image old = picAvatar.Image;
            picAvatar.Image = avatar;
            old?.Dispose();
        }

        private async Task LoadPostsAsync()
        {
            if (_user == null || _loadingPosts || IsDisposed) return;
            _loadingPosts = true;

            SetPostsStatus("Đang tải bài viết...", muted);

            try
            {
                List<PostItem> feed = await SupabaseHomeService.GetFeedAsync();
                if (IsDisposed) return;

                string friendId = (_user.Id ?? "").Trim();
                List<PostItem> posts = feed
                    .Where(p => string.Equals((p.UserId ?? "").Trim(), friendId, StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(p => p.CreatedAt)
                    .ToList();

                ClearPosts();
                UpdateStats(posts.Count);

                if (posts.Count == 0)
                {
                    SetPostsStatus("Người này chưa có bài viết nào hiển thị với bạn.", muted);
                    return;
                }

                flpPosts.SuspendLayout();
                try
                {
                    int cardWidth = GetPostWidth();
                    foreach (PostItem post in posts)
                    {
                        PostCardControl postCard = new PostCardControl
                        {
                            Width = cardWidth,
                            Margin = new Padding(0, 0, 0, 12)
                        };

                        postCard.PostRemoved += removedCard =>
                        {
                            flpPosts.Controls.Remove(removedCard);
                            removedCard.Dispose();
                            UpdateStats(flpPosts.Controls.OfType<PostCardControl>().Count());
                        };

                        postCard.CommentClicked += async (postItem, syncCardUi) =>
                        {
                            await OpenCommentBoxAsync(postItem, syncCardUi);
                        };

                        flpPosts.Controls.Add(postCard);
                        _ = postCard.BindAsync(post);
                    }
                }
                finally
                {
                    flpPosts.ResumeLayout(true);
                }

                ResizePostCards();
            }
            catch (Exception ex)
            {
                if (!IsDisposed)
                    SetPostsStatus("Không thể tải bài viết: " + ex.Message, Color.IndianRed);
            }
            finally
            {
                _loadingPosts = false;
            }
        }

        private void ClearPosts()
        {
            for (int i = flpPosts.Controls.Count - 1; i >= 0; i--)
            {
                Control ctrl = flpPosts.Controls[i];
                flpPosts.Controls.RemoveAt(i);
                ctrl.Dispose();
            }
        }

        private void SetPostsStatus(string text, Color color)
        {
            ClearPosts();

            Label lbl = new Label
            {
                Text = text,
                ForeColor = color,
                Font = new Font("Segoe UI", 10f, FontStyle.Regular),
                AutoSize = false,
                Size = new Size(GetPostWidth(), 70),
                Margin = new Padding(0, 8, 0, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };
            flpPosts.Controls.Add(lbl);
        }

        private int GetPostWidth()
        {
            return Math.Max(320, flpPosts.ClientSize.Width - 24);
        }

        private void ResizePostCards()
        {
            if (flpPosts == null || flpPosts.IsDisposed) return;

            int width = GetPostWidth();
            foreach (Control ctrl in flpPosts.Controls)
            {
                if (ctrl is PostCardControl || ctrl is Label)
                {
                    ctrl.Width = width;
                    int left = Math.Max(0, (flpPosts.ClientSize.Width - ctrl.Width) / 2);
                    ctrl.Margin = new Padding(left, 0, 0, 12);
                }
            }
        }

        private void UpdateStats(int postCount)
        {
            if (_user == null) return;

            string relation;
            switch ((_user.FriendStatus ?? "").ToLowerInvariant())
            {
                case "accepted":
                    relation = "Bạn bè";
                    break;
                case "pending_sent":
                    relation = "Đã gửi lời mời kết bạn";
                    break;
                case "pending_received":
                    relation = "Đang chờ bạn chấp nhận";
                    break;
                default:
                    relation = "Chưa kết bạn";
                    break;
            }

            lblStats.Text = postCount + " bài viết   •   " + relation;
            lblPostsTitle.Text = "Bài viết (" + postCount + ")";
        }

        // =========================
        // NÚT KẾT BẠN / HỦY KẾT BẠN
        // =========================

        private void UpdateActionButton()
        {
            if (btnAction == null || _user == null) return;

            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            switch ((_user.FriendStatus ?? "").ToLowerInvariant())
            {
                case "accepted":
                    btnAction.Text = "Hủy kết bạn";
                    btnAction.BackColor = Color.FromArgb(254, 226, 226);
                    btnAction.ForeColor = Color.FromArgb(220, 38, 38);
                    break;

                case "pending_sent":
                    btnAction.Text = "Đã gửi lời mời";
                    btnAction.BackColor = Color.FromArgb(240, 242, 245);
                    btnAction.ForeColor = Color.FromArgb(101, 103, 107);
                    break;

                case "pending_received":
                    btnAction.Text = "Chấp nhận kết bạn";
                    btnAction.BackColor = blue;
                    btnAction.ForeColor = Color.White;
                    break;

                default:
                    btnAction.Text = "Kết bạn";
                    btnAction.BackColor = blue;
                    btnAction.ForeColor = Color.White;
                    break;
            }
        }

        private async void BtnAction_Click(object sender, EventArgs e)
        {
            if (_user == null) return;

            btnAction.Enabled = false;
            string display = string.IsNullOrWhiteSpace(_user.DisplayName)
                ? (_user.Username ?? "người dùng này")
                : _user.DisplayName;

            try
            {
                string status = (_user.FriendStatus ?? "").ToLowerInvariant();

                if (status == "accepted")
                {
                    DialogResult confirm = MessageBox.Show(
                        "Bạn có chắc chắn muốn hủy kết bạn với " + display + " không?",
                        "Xác nhận hủy kết bạn",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm != DialogResult.Yes) return;

                    await SupabaseFriendService.UnfriendAsync(_user.FriendshipId, _user.Id);
                    _user.FriendStatus = "none";
                    _user.FriendshipId = null;
                    UpdateStats(flpPosts.Controls.OfType<PostCardControl>().Count());

                    MessageBox.Show("Đã hủy kết bạn với " + display + ".", "Thành công",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    FriendRemoved?.Invoke(this, EventArgs.Empty);
                }
                else if (status == "pending_received")
                {
                    await SupabaseFriendService.AcceptFriendRequestAsync(_user.FriendshipId, _user.Id);
                    _user.FriendStatus = "accepted";
                }
                else if (status == "pending_sent")
                {
                    await SupabaseFriendService.CancelFriendRequestAsync(_user.FriendshipId, _user.Id);
                    _user.FriendStatus = "none";
                    _user.FriendshipId = null;
                }
                else
                {
                    string newFriendshipId = await SupabaseFriendService.SendFriendRequestAsync(_user.Id);
                    _user.FriendshipId = newFriendshipId;
                    _user.FriendStatus = "pending_sent";
                }

                UpdateActionButton();
                UpdateStats(flpPosts.Controls.OfType<PostCardControl>().Count());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thao tác thất bại: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!btnAction.IsDisposed)
                    btnAction.Enabled = true;
            }
        }

        // =========================
        // BÌNH LUẬN
        // =========================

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
        // BO GÓC
        // =========================

        private void SetRounded(Control control, int radius)
        {
            ApplyRoundedRegion(control, radius);
            control.Resize += (s, e) => ApplyRoundedRegion(control, radius);
        }

        private void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0) return;

            using (GraphicsPath path = new GraphicsPath())
            {
                int d = radius * 2;
                path.AddArc(0, 0, d, d, 180, 90);
                path.AddArc(control.Width - d, 0, d, d, 270, 90);
                path.AddArc(control.Width - d, control.Height - d, d, d, 0, 90);
                path.AddArc(0, control.Height - d, d, d, 90, 90);
                path.CloseFigure();

                Region old = control.Region;
                control.Region = new Region(path);
                old?.Dispose();
            }
        }
    }
}

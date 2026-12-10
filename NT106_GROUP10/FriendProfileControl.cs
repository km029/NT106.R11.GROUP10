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

        // Phát sinh khi người dùng bấm nút "Quay lại".
        internal event EventHandler BackRequested;

        // Phát sinh khi hủy kết bạn thành công để trang cá nhân cập nhật lại.
        internal event EventHandler FriendRemoved;

        // Sự kiện phát sinh khi bấm nút "Nhắn tin"
        internal event Action<UserSearchResult> MessageRequested;

        public FriendProfileControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Trang trí bo góc / avatar tròn (chỉ áp dụng lúc chạy).
            UiHelper.StyleCard(card, 24, "#E5EAF3");
            UiHelper.StyleCircularAvatar(picAvatar);
            SetRounded(btnBack, 10);
            SetRounded(btnAction, 12);

            //Bo góc cho nút Nhắn tin
            if (btnMessage != null)
                SetRounded(btnMessage, 12);
        }

        // =========================
        // SỰ KIỆN GIAO DIỆN
        // =========================

        private void btnMessage_Click(object sender, EventArgs e)
        {
            if (_user == null) return;
            MessageRequested?.Invoke(_user);
        }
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
            // Chỉnh nhẹ: gọi CenterPostCards() để căn giữa bài viết nguyên bản.
            CenterPostCards();
        }

        private void FriendProfileControl_Resize(object sender, EventArgs e)
        {
        }

        private void ResizeHeader()
        {
            if (pnlHeader == null || lblName == null) return;

            int rightButtonsSpace = (btnMessage != null && btnMessage.Visible)
                ? (btnAction.Width + btnMessage.Width + 32)
                : (btnAction.Width + 24);
            int infoWidth = Math.Max(80, pnlHeader.Width - picAvatar.Right - 28 - rightButtonsSpace);

            lblName.Width = infoWidth;
            lblUsername.Width = infoWidth;
            lblStatus.Width = infoWidth;
            lblStats.Width = infoWidth;
            lblBio.Width = Math.Max(120, pnlHeader.Width - picAvatar.Right - 48);

            // Căn thẳng 2 nút bên góc phải, cách nhau 12px
            btnAction.Left = Math.Max(0, pnlHeader.Width - btnAction.Width - 12);
            if (btnMessage != null)
                btnMessage.Left = Math.Max(0, btnAction.Left - btnMessage.Width - 12);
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

            //Cập nhật đồng thời cả nút Nhắn tin và nút Trạng thái bạn bè
            UpdateActionButtons();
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
                  
                    foreach (PostItem post in posts)
                    {
                        PostCardControl postCard = new PostCardControl();

                        postCard.PostRemoved += removedCard =>
                        {
                            flpPosts.Controls.Remove(removedCard);
                            removedCard.Dispose();
                            UpdateStats(flpPosts.Controls.OfType<PostCardControl>().Count());
                        };

                        postCard.CommentClicked += (postItem, syncCardUi) =>
                        {
                            CommentBoxControl.ShowModal(this.FindForm(), postItem, syncCardUi);
                        };

                        flpPosts.Controls.Add(postCard);
                        _ = postCard.BindAsync(post);
                    }
                }
                finally
                {
                    flpPosts.ResumeLayout(true);
                }

                CenterPostCards();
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
                Size = new Size(Math.Max(200, flpPosts.ClientSize.Width - 20), 140),
                Margin = new Padding(0, 8, 0, 0),
                TextAlign = ContentAlignment.MiddleCenter
            };
            flpPosts.Controls.Add(lbl);
        }

        

    

        //Căn giữa ngang các thẻ bài viết nguyên bản trong flpPosts (thay thế GetPostWidth & ResizePostCards)
        private void CenterPostCards()
        {
            if (flpPosts == null || flpPosts.IsDisposed) return;

            int availWidth = flpPosts.ClientSize.Width;
            foreach (Control ctrl in flpPosts.Controls)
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

        private void UpdateStats(int postCount)
        {
            lblStats.Text = postCount + " bài viết";
            lblPostsTitle.Text = "Bài viết (" + postCount + ")";
        }

        // =========================
        // NÚT KẾT BẠN / HỦY KẾT BẠN
        // =========================

        private void UpdateActionButtons()
        {
            if (btnAction == null || _user == null) return;

            string status = (_user.FriendStatus ?? "").ToLowerInvariant();
            bool isFriend = status == "accepted";

            // Nút Nhắn tin: xanh nhạt chữ xanh đồng bộ với app (ẩn & vô hiệu hóa khi chưa là bạn bè)
            if (btnMessage != null)
            {
                btnMessage.Text = "Nhắn tin";
                btnMessage.FlatStyle = FlatStyle.Flat;
                btnMessage.UseVisualStyleBackColor = false;
                btnMessage.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                btnMessage.BackColor = Color.FromArgb(235, 243, 255);
                btnMessage.ForeColor = blue;

                btnMessage.Enabled = isFriend;
                btnMessage.Visible = isFriend;
            }

            // Nút Trạng thái bạn bè: dùng màu xanh app, đã gửi lời mời nhưng chưa chấp nhận thì màu xám
            btnAction.FlatStyle = FlatStyle.Flat;
            btnAction.UseVisualStyleBackColor = false;
            btnAction.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);

            switch (status)
            {
                case "accepted":
                    btnAction.Text = "Bạn bè";
                    btnAction.BackColor = blue;
                    btnAction.ForeColor = Color.White;
                    break;

                case "pending_sent":
                    btnAction.Text = "Đã gửi lời mời";
                    btnAction.BackColor = Color.FromArgb(240, 242, 245);
                    btnAction.ForeColor = Color.FromArgb(101, 103, 107);
                    break;

                case "pending_received":
                    btnAction.Text = "Chấp nhận";
                    btnAction.BackColor = blue;
                    btnAction.ForeColor = Color.White;
                    break;

                default:
                    btnAction.Text = "Kết bạn";
                    btnAction.BackColor = blue;
                    btnAction.ForeColor = Color.White;
                    break;
            }

            ResizeHeader();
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

                UpdateActionButtons();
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
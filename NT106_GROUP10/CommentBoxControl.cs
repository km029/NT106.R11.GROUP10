using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class CommentBoxControl : UserControl
    {
        private PostItem _post;
        private Action _onPostSynced; // Callback cập nhật lại số Like/Comment trên PostCardControl phía ngoài
        private bool _isTogglingLike = false;

        public event Action CloseRequested;

        public CommentBoxControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Bo góc hộp thoại modal, khung nhập bình luận, nút đóng và cắt avatar tròn
            UiHelper.StyleCard(this, radius: 14, borderHex: "#CED0D4");
            UiHelper.StyleCard(pnlInputPill, radius: 18, borderHex: "#F0F2F5");
            UiHelper.StyleCard(btnClose, radius: 17, borderHex: "#E4E6EB");
            UiHelper.StyleCircularAvatar(picPostAuthorAvatar);
            UiHelper.StyleCircularAvatar(picMyAvatar);

            // Vẽ các đường kẻ phân chia tiêu đề trên, thanh nhập liệu dưới và khu vực nút Thích/Bình luận
            pnlTop.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColorTranslator.FromHtml("#E4E6EB"), 1f))
                    e.Graphics.DrawLine(pen, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };
            pnlBottom.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColorTranslator.FromHtml("#E4E6EB"), 1f))
                    e.Graphics.DrawLine(pen, 0, 0, pnlBottom.Width, 0);
            };
            pnlPostActions.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColorTranslator.FromHtml("#CED0D4"), 1f))
                {
                    e.Graphics.DrawLine(pen, 0, 26, pnlPostActions.Width, 26);
                    e.Graphics.DrawLine(pen, 0, pnlPostActions.Height - 1, pnlPostActions.Width, pnlPostActions.Height - 1);
                }
            };

            // Bấm vào số lượt thích để xem danh sách người đã thích
            lblPostStats.Cursor = Cursors.Hand;
            lblPostStats.Click += async (s, e) =>
            {
                if (_post == null) return;
                try
                {
                    List<string> likers = await SupabaseHomeService.GetPostLikesAsync(_post.Id);
                    string msg = likers.Count == 0
                        ? "Chưa có ai thích bài viết này."
                        : "• " + string.Join("\n• ", likers);
                    MessageBox.Show(msg, $"Những người đã thích ({likers.Count})", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi tải danh sách lượt thích");
                }
            };

            // Gắn sự kiện đóng hộp thoại, thích bài viết và gửi bình luận (bằng nút hoặc phím Enter)
            btnClose.Click += (s, e) =>
            {
                this.Visible = false;
                CloseRequested?.Invoke();
            };
            btnModalLike.Click += async (s, e) => await HandleModalLikeAsync();
            btnModalCommentFocus.Click += (s, e) => txtComment.Focus();
            btnSend.Click += async (s, e) => await SendCommentAsync();
            txtComment.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true; // Chặn tiếng "bíp" mặc định của WinForms khi nhấn Enter
                    await SendCommentAsync();
                }
            };
        }

        // Hiển thị CommentBoxControl dưới dạng cửa sổ Modal kèm lớp nền đen mờ phủ lên Form chính
        public static void ShowModal(IWin32Window owner, PostItem post, Action onPostSynced)
        {
            Form parentForm = owner as Form ?? Control.FromHandle(owner.Handle)?.FindForm();
            if (parentForm == null) return;

            bool isClosing = false;

            // Form nền đen mờ (Opacity = 0.45) che phủ toàn bộ cửa sổ chính
            var backdrop = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = parentForm.Bounds,
                BackColor = Color.Black,
                Opacity = 0.45,
                ShowInTaskbar = false
            };

            // Form chứa hộp thoại bình luận, dùng TransparencyKey để làm trong suốt phần viền ngoài góc bo tròn
            var modalForm = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                ShowInTaskbar = false,
                KeyPreview = true,
                BackColor = Color.FromArgb(1, 2, 3),
                TransparencyKey = Color.FromArgb(1, 2, 3)
            };

            var commentBox = new CommentBoxControl { Dock = DockStyle.Fill };
            modalForm.ClientSize = commentBox.Size;
            modalForm.Location = new Point(
                parentForm.Left + (parentForm.Width - modalForm.Width) / 2,
                parentForm.Top + (parentForm.Height - modalForm.Height) / 2
            );
            modalForm.Controls.Add(commentBox);

            // Hàm đóng đồng thời cả hộp thoại và lớp nền mờ, mở khóa lại Form chính
            void CloseModal()
            {
                if (isClosing) return;
                isClosing = true;

                if (!parentForm.IsDisposed)
                {
                    parentForm.Enabled = true;
                    parentForm.Activate();
                }

                if (!modalForm.IsDisposed)
                {
                    modalForm.Close();
                    modalForm.Dispose();
                }

                if (!backdrop.IsDisposed)
                {
                    backdrop.Close();
                    backdrop.Dispose();
                }
            }

            // Bấm ra vùng nền đen bên ngoài hoặc nhấn phím ESC để đóng hộp thoại
            backdrop.MouseDown += (s, e) => CloseModal();
            commentBox.CloseRequested += CloseModal;
            modalForm.FormClosed += (s, e) => CloseModal();
            modalForm.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Escape)
                {
                    e.SuppressKeyPress = true;
                    CloseModal();
                }
            };

            parentForm.Enabled = false; // Khóa tương tác với Form chính phía sau

            backdrop.Show(parentForm);
            modalForm.Show(backdrop);

            // Tải nội dung bài viết và danh sách bình luận ngay khi hộp thoại hiển thị
            modalForm.Shown += async (s, e) =>
            {
                if (!commentBox.IsDisposed)
                    await commentBox.OpenAsync(post, onPostSynced);
            };
        }

        // Nạp thông tin bài viết xem trước và tải song song hình ảnh + danh sách bình luận
        public async Task OpenAsync(PostItem post, Action onPostSynced)
        {
            _post = post;
            _onPostSynced = onPostSynced;

            lblTitle.Text = "Bài viết của " + post.AuthorName;
            lblPostAuthorName.Text = post.AuthorName;
            lblPostTime.Text = SupabaseHomeService.FormatRelativeTime(post.CreatedAt)
                             + "  •  " + SupabaseHomeService.FormatPrivacyBadge(post.Privacy);
            txtComment.Clear();

            // Sắp xếp lại chiều cao phần xem trước bài viết tùy theo việc có caption hay ảnh không
            int currentY = 48;
            if (string.IsNullOrWhiteSpace(post.Caption))
            {
                lblPostCaption.Visible = false;
            }
            else
            {
                lblPostCaption.Visible = true;
                lblPostCaption.Text = post.Caption;
                lblPostCaption.Top = currentY;
                currentY = lblPostCaption.Bottom + 10;
            }

            if (string.IsNullOrWhiteSpace(post.ImageUrl))
            {
                picPostImage.Visible = false;
            }
            else
            {
                picPostImage.Visible = true;
                picPostImage.Top = currentY;
                currentY = picPostImage.Bottom + 8;
            }

            pnlPostActions.Top = currentY;
            pnlPostPreview.Height = pnlPostActions.Bottom + 4;

            UpdatePostStatsUi();

            this.Visible = true;
            this.BringToFront();
            txtComment.Focus();

            // Tải đồng thời 3 ảnh và danh sách bình luận từ Supabase
            Task<Image> postAvatarTask = SupabaseHomeService.LoadImageFromUrlAsync(post.AuthorAvatar);
            Task<Image> myAvatarTask = SupabaseHomeService.LoadImageFromUrlAsync(UserSession.AvatarUrl);
            Task<Image> postImgTask = string.IsNullOrWhiteSpace(post.ImageUrl)
                ? Task.FromResult<Image>(null)
                : SupabaseHomeService.LoadImageFromUrlAsync(post.ImageUrl);

            await Task.WhenAll(postAvatarTask, myAvatarTask, postImgTask, LoadCommentsAsync());

            if (IsDisposed) return;
            if (postAvatarTask.Result != null) picPostAuthorAvatar.Image = postAvatarTask.Result;
            if (myAvatarTask.Result != null) picMyAvatar.Image = myAvatarTask.Result;
            if (postImgTask.Result != null) picPostImage.Image = postImgTask.Result;
        }

        // Cập nhật trạng thái nút Thích và số lượt tương tác trong hộp thoại
        private void UpdatePostStatsUi()
        {
            if (_post == null) return;
            lblPostStats.Text = $"👍 {_post.LikeCount}   •   {_post.CommentCount} bình luận";
            btnModalLike.Text = _post.IsLiked ? "👍  Đã thích" : "👍  Thích";
            btnModalLike.ForeColor = _post.IsLiked
                ? ColorTranslator.FromHtml("#0866FF")
                : ColorTranslator.FromHtml("#65676B");
        }

        // Xử lý Thích bài viết ngay trong hộp thoại và đồng bộ ngược lại PostCardControl
        private async Task HandleModalLikeAsync()
        {
            if (_post == null || _isTogglingLike) return;
            _isTogglingLike = true;

            bool prevLiked = _post.IsLiked;
            int prevCount = _post.LikeCount;
            _post.IsLiked = !_post.IsLiked;
            _post.LikeCount += _post.IsLiked ? 1 : -1;
            UpdatePostStatsUi();
            _onPostSynced?.Invoke();

            try
            {
                ToggleLikeResult res = await SupabaseHomeService.ToggleLikeAsync(_post.Id);
                if (res != null && !IsDisposed)
                {
                    _post.IsLiked = res.IsLiked;
                    _post.LikeCount = res.LikeCount;
                    UpdatePostStatsUi();
                    _onPostSynced?.Invoke();
                }
            }
            catch
            {
                _post.IsLiked = prevLiked;
                _post.LikeCount = prevCount;
                if (!IsDisposed) UpdatePostStatsUi();
                _onPostSynced?.Invoke();
            }
            finally
            {
                _isTogglingLike = false;
            }
        }

        // Tải danh sách bình luận từ Supabase và hiển thị bằng các CommentItemControl
        private async Task LoadCommentsAsync()
        {
            List<CommentItem> comments = await SupabaseHomeService.GetCommentsAsync(_post.Id);
            if (IsDisposed) return;

            _post.CommentCount = comments.Count;
            UpdatePostStatsUi();
            _onPostSynced?.Invoke();

            flpBody.SuspendLayout();
            // Xóa các bình luận cũ nhưng giữ lại khung xem trước bài viết pnlPostPreview ở trên cùng
            for (int i = flpBody.Controls.Count - 1; i >= 0; i--)
            {
                if (flpBody.Controls[i] != pnlPostPreview)
                {
                    Control old = flpBody.Controls[i];
                    flpBody.Controls.RemoveAt(i);
                    old.Dispose();
                }
            }

            if (comments.Count == 0)
            {
                flpBody.Controls.Add(new Label
                {
                    Text = "Chưa có bình luận nào. Hãy viết bình luận đầu tiên nhé!",
                    ForeColor = Color.FromArgb(101, 103, 107),
                    Font = new Font("Segoe UI", 9.5F),
                    AutoSize = true,
                    Padding = new Padding(4, 12, 0, 12)
                });
            }
            else
            {
                foreach (var c in comments)
                {
                    var item = new CommentItemControl();
                    // Khi xóa 1 bình luận thì tự động nạp lại danh sách và cập nhật số lượng
                    item.CommentDeleted += async () => await LoadCommentsAsync();
                    flpBody.Controls.Add(item);
                    _ = item.BindAsync(c);
                }
            }

            flpBody.ResumeLayout();
        }

        // Gửi bình luận mới lên Supabase và cuộn xuống bình luận vừa đăng
        private async Task SendCommentAsync()
        {
            if (string.IsNullOrWhiteSpace(txtComment.Text) || _post == null) return;

            btnSend.Enabled = false;
            string text = txtComment.Text;
            txtComment.Clear();

            try
            {
                await SupabaseHomeService.AddCommentAsync(_post.Id, text);
                await LoadCommentsAsync();
                flpBody.ScrollControlIntoView(flpBody.Controls[flpBody.Controls.Count - 1]);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi gửi bình luận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSend.Enabled = true;
                txtComment.Focus();
            }
        }
    }
}
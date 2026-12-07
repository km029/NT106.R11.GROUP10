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
        private Action _onPostSynced;
        private bool _isTogglingLike = false;

        public event Action CloseRequested;

        public CommentBoxControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            UiHelper.StyleCard(this, radius: 14, borderHex: "#CED0D4");
            UiHelper.StyleCard(pnlInputPill, radius: 18, borderHex: "#F0F2F5");
            UiHelper.StyleCard(btnClose, radius: 17, borderHex: "#E4E6EB");
            UiHelper.StyleCircularAvatar(picPostAuthorAvatar);
            UiHelper.StyleCircularAvatar(picMyAvatar);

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
                    e.SuppressKeyPress = true;
                    await SendCommentAsync();
                }
            };
        }

        public static void ShowModal(IWin32Window owner, PostItem post, Action onPostSynced)
        {
            Form parentForm = owner as Form ?? Control.FromHandle(owner.Handle)?.FindForm();
            if (parentForm == null) return;

            bool isClosing = false;

            var backdrop = new Form
            {
                FormBorderStyle = FormBorderStyle.None,
                StartPosition = FormStartPosition.Manual,
                Bounds = parentForm.Bounds,
                BackColor = Color.Black,
                Opacity = 0.45,
                ShowInTaskbar = false
            };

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

            parentForm.Enabled = false;

            backdrop.Show(parentForm);
            modalForm.Show(backdrop);

            modalForm.Shown += async (s, e) =>
            {
                if (!commentBox.IsDisposed)
                    await commentBox.OpenAsync(post, onPostSynced);
            };
        }

        public async Task OpenAsync(PostItem post, Action onPostSynced)
        {
            _post = post;
            _onPostSynced = onPostSynced;

            lblTitle.Text = "Bài viết của " + post.AuthorName;
            lblPostAuthorName.Text = post.AuthorName;
            lblPostTime.Text = SupabaseHomeService.FormatRelativeTime(post.CreatedAt)
                             + "  •  " + SupabaseHomeService.FormatPrivacyBadge(post.Privacy);
            txtComment.Clear();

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

        private void UpdatePostStatsUi()
        {
            if (_post == null) return;
            lblPostStats.Text = $"👍 {_post.LikeCount}   •   {_post.CommentCount} bình luận";
            btnModalLike.Text = _post.IsLiked ? "👍  Đã thích" : "👍  Thích";
            btnModalLike.ForeColor = _post.IsLiked
                ? ColorTranslator.FromHtml("#0866FF")
                : ColorTranslator.FromHtml("#65676B");
        }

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

        private async Task LoadCommentsAsync()
        {
            List<CommentItem> comments = await SupabaseHomeService.GetCommentsAsync(_post.Id);
            if (IsDisposed) return;

            _post.CommentCount = comments.Count;
            UpdatePostStatsUi();
            _onPostSynced?.Invoke();

            flpBody.SuspendLayout();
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
                    item.CommentDeleted += async () => await LoadCommentsAsync();
                    flpBody.Controls.Add(item);
                    _ = item.BindAsync(c);
                }
            }

            flpBody.ResumeLayout();
        }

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
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class CommentItemControl : UserControl
    {
        private CommentItem _comment;

        public event Func<Task> CommentDeleted;

        public CommentItemControl()
        {
            InitializeComponent();
            UiHelper.StyleCircularAvatar(picAvatar);
            UiHelper.StyleCard(pnlBubble, radius: 14, borderHex: "#F0F2F5");
            UiHelper.StyleCard(pnlEdit, radius: 12, borderHex: "#CED0D4");
            UiHelper.AddHoverEffect(lblOptions, Color.White, ColorTranslator.FromHtml("#F0F2F5"));

            lblOptions.Click += LblOptions_Click;
            btnCancelEdit.Click += (s, e) => SetEditMode(false);
            btnSaveEdit.Click += async (s, e) => await SaveEditAsync();
            txtEdit.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    await SaveEditAsync();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    SetEditMode(false);
                }
            };
        }

        internal async Task BindAsync(CommentItem comment)
        {
            _comment = comment;
            lblName.Text = comment.AuthorName;
            lblText.Text = comment.Content;
            lblTime.Text = SupabaseHomeService.FormatRelativeTime(comment.CreatedAt);

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            lblOptions.Visible = !string.IsNullOrEmpty(comment.UserId) &&
                                 string.Equals(comment.UserId, currentUserId, StringComparison.OrdinalIgnoreCase);

            RepositionElements();

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(comment.AuthorAvatar);
            if (avatar != null && !IsDisposed)
            {
                picAvatar.Image?.Dispose();
                picAvatar.Image = avatar;
            }
        }

        private void RepositionElements()
        {
            pnlBubble.PerformLayout();
            lblOptions.Location = new Point(pnlBubble.Right + 6, pnlBubble.Top + 8);
            lblTime.Location = new Point(pnlBubble.Left + 10, pnlBubble.Bottom + 3);
        }

        private void LblOptions_Click(object sender, EventArgs e)
        {
            var menu = new ContextMenuStrip { Font = new Font("Segoe UI", 9.5F) };
            menu.Closed += (s, args) => BeginInvoke((Action)(() => menu.Dispose()));

            menu.Items.Add("✏️  Chỉnh sửa", null, (s, args) => SetEditMode(true));
            var itemDelete = menu.Items.Add("🗑️  Xóa", null, async (s, args) => await DeleteAsync());
            itemDelete.ForeColor = Color.FromArgb(220, 38, 38);

            menu.Show(lblOptions, new Point(0, lblOptions.Height));
        }

        private void SetEditMode(bool editing)
        {
            if (editing) txtEdit.Text = _comment.Content;

            pnlEdit.Visible = editing;
            pnlBubble.Visible = !editing;
            lblOptions.Visible = !editing;
            lblTime.Visible = !editing;

            if (editing)
            {
                txtEdit.Focus();
                txtEdit.SelectAll();
            }
            else
            {
                RepositionElements();
            }
        }

        private async Task SaveEditAsync()
        {
            string updated = txtEdit.Text.Trim();
            if (string.IsNullOrWhiteSpace(updated) || updated == _comment.Content)
            {
                SetEditMode(false);
                return;
            }

            btnSaveEdit.Enabled = false;
            try
            {
                await SupabaseHomeService.UpdateCommentAsync(_comment.Id, updated);
                if (IsDisposed) return;

                _comment.Content = updated;
                lblText.Text = updated;
                SetEditMode(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi sửa bình luận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (!IsDisposed) btnSaveEdit.Enabled = true;
            }
        }

        private async Task DeleteAsync()
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa bình luận này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await SupabaseHomeService.DeleteCommentAsync(_comment.Id);
                if (CommentDeleted != null) await CommentDeleted.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa bình luận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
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
            btnCancelEdit.Click += (s, e) => ExitEditMode();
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
                    ExitEditMode();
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
            bool isMine = !string.IsNullOrEmpty(comment.UserId) &&
                          string.Equals(comment.UserId, currentUserId, StringComparison.OrdinalIgnoreCase);
            lblOptions.Visible = isMine;

            RepositionElements();

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(comment.AuthorAvatar);
            if (avatar != null && !IsDisposed) picAvatar.Image = avatar;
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

            var itemEdit = new ToolStripMenuItem("✏️  Chỉnh sửa");
            itemEdit.Click += (s, args) => EnterEditMode();

            var itemDelete = new ToolStripMenuItem("🗑️  Xóa");
            itemDelete.ForeColor = Color.FromArgb(220, 38, 38);
            itemDelete.Click += async (s, args) => await DeleteAsync();

            menu.Items.Add(itemEdit);
            menu.Items.Add(itemDelete);
            menu.Show(lblOptions, new Point(0, lblOptions.Height));
        }

        private void EnterEditMode()
        {
            txtEdit.Text = _comment.Content;
            pnlBubble.Visible = false;
            lblOptions.Visible = false;
            lblTime.Visible = false;
            pnlEdit.Visible = true;
            txtEdit.Focus();
            txtEdit.SelectAll();
        }

        private void ExitEditMode()
        {
            pnlEdit.Visible = false;
            pnlBubble.Visible = true;
            lblOptions.Visible = true;
            lblTime.Visible = true;
            RepositionElements();
        }

        private async Task SaveEditAsync()
        {
            string updated = txtEdit.Text.Trim();
            if (string.IsNullOrWhiteSpace(updated) || updated == _comment.Content)
            {
                ExitEditMode();
                return;
            }

            btnSaveEdit.Enabled = false;
            try
            {
                await SupabaseHomeService.UpdateCommentAsync(_comment.Id, updated);
                _comment.Content = updated;
                lblText.Text = updated;
                ExitEditMode();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi sửa bình luận", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSaveEdit.Enabled = true;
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
using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class CommentItemControl : UserControl
    {
        private CommentItem _comment;

        // Sự kiện báo cho CommentBoxControl khi bình luận này bị xóa
        public event Func<Task> CommentDeleted;

        public CommentItemControl()
        {
            InitializeComponent();
            // Cắt avatar hình tròn và bo góc bong bóng bình luận + khung sửa bình luận
            UiHelper.StyleCircularAvatar(picAvatar);
            UiHelper.StyleCard(pnlBubble, radius: 14, borderHex: "#F0F2F5");
            UiHelper.StyleCard(pnlEdit, radius: 12, borderHex: "#CED0D4");
            UiHelper.AddHoverEffect(lblOptions, Color.White, ColorTranslator.FromHtml("#F0F2F5"));

            // Gắn sự kiện mở menu Sửa/Xóa và lưu/hủy khi chỉnh sửa bình luận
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

        // Gán dữ liệu bình luận và kiểm tra quyền sở hữu để hiện nút tùy chọn (•••)
        internal async Task BindAsync(CommentItem comment)
        {
            _comment = comment;
            lblName.Text = comment.AuthorName;
            lblText.Text = comment.Content;
            lblTime.Text = SupabaseHomeService.FormatRelativeTime(comment.CreatedAt);

            // Chỉ hiển thị nút Sửa/Xóa nếu bình luận này thuộc về người dùng đang đăng nhập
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

        // Căn chỉnh vị trí nút 3 chấm và nhãn thời gian bám theo kích thước bong bóng nội dung
        private void RepositionElements()
        {
            pnlBubble.PerformLayout();
            lblOptions.Location = new Point(pnlBubble.Right + 6, pnlBubble.Top + 8);
            lblTime.Location = new Point(pnlBubble.Left + 10, pnlBubble.Bottom + 3);
        }

        // Hiển thị menu Chỉnh sửa / Xóa bình luận
        private void LblOptions_Click(object sender, EventArgs e)
        {
            var menu = new ContextMenuStrip { Font = new Font("Segoe UI", 9.5F) };
            menu.Closed += (s, args) => BeginInvoke((Action)(() => menu.Dispose()));

            menu.Items.Add("✏️  Chỉnh sửa", null, (s, args) => SetEditMode(true));
            var itemDelete = menu.Items.Add("🗑️  Xóa", null, async (s, args) => await DeleteAsync());
            itemDelete.ForeColor = Color.FromArgb(220, 38, 38);

            menu.Show(lblOptions, new Point(0, lblOptions.Height));
        }

        // Chuyển đổi qua lại giữa chế độ xem bong bóng bình luận và ô nhập chỉnh sửa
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

        // Cập nhật nội dung bình luận đã sửa lên Supabase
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

        // Xóa bình luận khỏi Supabase và báo CommentBoxControl tải lại danh sách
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
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class PostCardControl : UserControl
    {
        private PostItem _post; // Dữ liệu bài viết đang gắn với thẻ này
        private bool _isTogglingLike = false; // Cờ chặn spam nút Thích liên tục

        // Các control phục vụ chế độ chỉnh sửa bài viết trực tiếp (Inline Editor)
        private Panel _pnlEditor;
        private ComboBox _cboEditPrivacy;
        private TextBox _txtEditCaption;
        private Button _btnRemovePhoto;
        private string _pendingNewImagePath;
        private bool _removeExistingImage;
        private bool _hasOwnedPostImage = false;

        // Sự kiện báo cho HomeControl khi bài viết bị xóa hoặc ẩn khỏi bảng tin
        public event Action<PostCardControl> PostRemoved;
        // Sự kiện mở hộp thoại bình luận, truyền kèm callback đồng bộ lại giao diện thẻ
        public event Action<PostItem, Action> CommentClicked;

        public PostCardControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Bo góc thẻ bài viết, cắt tròn avatar tác giả và tạo hiệu ứng hover cho nút 3 chấm
            UiHelper.StyleCard(this, radius: 12, borderHex: "#CED0D4");
            UiHelper.StyleCircularAvatar(picAuthorAvatar);
            UiHelper.AddHoverEffect(lblOptions, Color.White, ColorTranslator.FromHtml("#F0F2F5"));

            // Vẽ đường kẻ ngăn cách giữa dòng thống kê (lượt thích/bình luận) và 2 nút hành động
            pnlFooter.Paint += (s, e) =>
            {
                using (var pen = new Pen(ColorTranslator.FromHtml("#CED0D4"), 1f))
                    e.Graphics.DrawLine(pen, 16, 34, pnlFooter.Width - 16, 34);
            };

            BuildPostEditor(); // Khởi tạo sẵn khung chỉnh sửa bài viết (ẩn mặc định)

            // Gắn sự kiện tương tác trên thẻ bài viết
            lblLikeStat.Cursor = Cursors.Hand;
            lblLikeStat.Click += async (s, e) => await ShowLikesListAsync();
            lblOptions.Click += LblOptions_Click;
            btnLike.Click += async (s, e) => await HandleLikeClickAsync();
            btnComment.Click += (s, e) => HandleCommentClick();
            lblCommentStat.Click += (s, e) => HandleCommentClick();
        }

        // Hàm tiện ích tạo nhanh các nút bấm phẳng cho khung chỉnh sửa bài viết
        private Button CreateEditorButton(string text, Color backColor, Color foreColor, Point location, Size size)
        {
            var btn = new Button
            {
                Text = text,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = location,
                Size = size
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // Xây dựng giao diện chỉnh sửa bài viết trực tiếp ngay trên thẻ
        private void BuildPostEditor()
        {
            _pnlEditor = new Panel { BackColor = Color.White, Dock = DockStyle.Top, Height = 142, Visible = false };

            _cboEditPrivacy = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#E4E6EB"),
                Location = new Point(16, 4),
                Size = new Size(140, 26),
                Cursor = Cursors.Hand
            };
            _cboEditPrivacy.Items.AddRange(new object[] { "🌐 Công khai", "👥 Bạn bè", "🔒 Chỉ mình tôi" });

            _txtEditCaption = new TextBox
            {
                Multiline = true,
                Font = new Font("Segoe UI", 10F),
                BorderStyle = BorderStyle.FixedSingle,
                Location = new Point(16, 36),
                Size = new Size(526, 62)
            };

            // Nút chọn ảnh mới thay thế ảnh hiện tại
            var btnChangePhoto = CreateEditorButton("🖼️ Đổi / Thêm ảnh", ColorTranslator.FromHtml("#F0F2F5"), ColorTranslator.FromHtml("#16A34A"), new Point(16, 105), new Size(126, 28));
            btnChangePhoto.Click += (s, e) =>
            {
                using (var ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Hình ảnh (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        DisposeOwnedPostImage();
                        _pendingNewImagePath = ofd.FileName;
                        _removeExistingImage = false;
                        using (var ms = new MemoryStream(File.ReadAllBytes(_pendingNewImagePath)))
                            picPostImage.Image = Image.FromStream(ms);
                        _hasOwnedPostImage = true;
                        picPostImage.Visible = true;
                        _btnRemovePhoto.Visible = true;
                        RefreshLayoutAndStats();
                    }
                }
            };

            // Nút xóa bỏ ảnh khỏi bài viết
            _btnRemovePhoto = CreateEditorButton("✕ Xóa ảnh", Color.FromArgb(254, 226, 226), Color.FromArgb(220, 38, 38), new Point(148, 105), new Size(82, 28));
            _btnRemovePhoto.Click += (s, e) =>
            {
                DisposeOwnedPostImage();
                _pendingNewImagePath = null;
                _removeExistingImage = true;
                picPostImage.Image = null;
                picPostImage.Visible = false;
                _btnRemovePhoto.Visible = false;
                RefreshLayoutAndStats();
            };

            var btnCancel = CreateEditorButton("Hủy", ColorTranslator.FromHtml("#E4E6EB"), Color.FromArgb(5, 5, 5), new Point(380, 105), new Size(60, 28));
            btnCancel.Click += async (s, e) => await ExitEditModeAsync();

            var btnSave = CreateEditorButton("Lưu thay đổi", ColorTranslator.FromHtml("#0866FF"), Color.White, new Point(446, 105), new Size(96, 28));
            btnSave.Click += async (s, e) => await SaveEditedPostAsync(btnSave);

            _pnlEditor.Controls.AddRange(new Control[] { _cboEditPrivacy, _txtEditCaption, btnChangePhoto, _btnRemovePhoto, btnCancel, btnSave });
            this.Controls.Add(_pnlEditor);
            // Đặt khung chỉnh sửa ngay vị trí của pnlCaption
            this.Controls.SetChildIndex(_pnlEditor, this.Controls.GetChildIndex(pnlCaption));
        }

        // Giải phóng bộ nhớ ảnh bài viết do control tự cấp phát
        private void DisposeOwnedPostImage()
        {
            if (_hasOwnedPostImage && picPostImage.Image != null)
            {
                picPostImage.Image.Dispose();
                picPostImage.Image = null;
            }
            _hasOwnedPostImage = false;
        }

        // Đổ dữ liệu bài viết vào thẻ và tải song song avatar tác giả + ảnh bài viết
        internal async Task BindAsync(PostItem post)
        {
            _post = post;
            lblAuthorName.Text = post.AuthorName;
            RefreshLayoutAndStats();

            var avatarTask = SupabaseHomeService.LoadImageFromUrlAsync(post.AuthorAvatar);
            var postImgTask = string.IsNullOrWhiteSpace(post.ImageUrl)
                ? Task.FromResult<Image>(null)
                : SupabaseHomeService.LoadImageFromUrlAsync(post.ImageUrl);
            await Task.WhenAll(avatarTask, postImgTask);

            if (IsDisposed) return;
            if (avatarTask.Result != null) picAuthorAvatar.Image = avatarTask.Result;
            if (postImgTask.Result != null)
            {
                DisposeOwnedPostImage();
                picPostImage.Image = postImgTask.Result;
                _hasOwnedPostImage = true;
            }
        }

        // Tự động tính chiều cao thẻ bài viết theo nội dung/ảnh thực tế và cập nhật số liệu Like/Comment
        public void RefreshLayoutAndStats()
        {
            if (_post == null || IsDisposed) return;

            lblTime.Text = SupabaseHomeService.FormatRelativeTime(_post.CreatedAt)
                         + " • " + SupabaseHomeService.FormatPrivacyBadge(_post.Privacy);

            // Ẩn khung caption nếu bài chỉ có ảnh hoặc đang mở khung sửa bài
            if (_pnlEditor.Visible || string.IsNullOrWhiteSpace(_post.Caption))
            {
                pnlCaption.Visible = false;
                pnlCaption.Height = 0;
            }
            else
            {
                pnlCaption.Visible = true;
                lblCaption.Text = _post.Caption;
                pnlCaption.Height = lblCaption.PreferredHeight + 14;
            }

            bool hasImage = _pnlEditor.Visible
                ? (!_removeExistingImage && (!string.IsNullOrWhiteSpace(_post.ImageUrl) || !string.IsNullOrEmpty(_pendingNewImagePath)))
                : !string.IsNullOrWhiteSpace(_post.ImageUrl);
            picPostImage.Visible = hasImage;

            // Cộng dồn chiều cao các phần đang hiển thị để thẻ bài viết co giãn vừa khít nội dung
            int captionAreaHeight = _pnlEditor.Visible ? _pnlEditor.Height : (pnlCaption.Visible ? pnlCaption.Height : 0);
            this.Height = pnlHeader.Height + captionAreaHeight + (hasImage ? picPostImage.Height : 0) + pnlFooter.Height + 3;

            lblLikeStat.Text = "👍  " + _post.LikeCount;
            btnLike.Text = _post.IsLiked ? "👍  Đã thích" : "👍  Thích";
            btnLike.ForeColor = _post.IsLiked ? ColorTranslator.FromHtml("#0866FF") : ColorTranslator.FromHtml("#65676B");
            lblCommentStat.Text = _post.CommentCount + " bình luận";
        }

        // Hiển thị danh sách tên những người đã nhấn thích bài viết
        private async Task ShowLikesListAsync()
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
        }

        // Mở menu tùy chọn (•••): phân quyền Sửa/Xóa nếu là chủ bài viết, ngược lại chỉ cho Ẩn bài
        private void LblOptions_Click(object sender, EventArgs e)
        {
            var menu = new ContextMenuStrip { Font = new Font("Segoe UI", 9.5F) };
            menu.Closed += (s, args) => BeginInvoke((Action)(() => menu.Dispose()));

            if (!string.IsNullOrWhiteSpace(_post.Caption))
                menu.Items.Add("📋  Sao chép nội dung", null, (s, args) => Clipboard.SetText(_post.Caption));

            string currentUserId = SupabaseHomeService.GetCurrentUserId();
            if (string.Equals(_post.UserId, currentUserId, StringComparison.OrdinalIgnoreCase))
            {
                menu.Items.Add("✏️  Chỉnh sửa bài viết", null, (s, args) => EnterEditMode());
                var itemDelete = menu.Items.Add("🗑️  Xóa bài viết", null, async (s, args) => await HandleDeletePostAsync());
                itemDelete.ForeColor = Color.FromArgb(220, 38, 38);
            }
            else
            {
                menu.Items.Add("🙈  Ẩn bài viết này", null, (s, args) => PostRemoved?.Invoke(this));
            }

            menu.Show(lblOptions, new Point(0, lblOptions.Height));
        }

        // Chuyển thẻ bài viết sang chế độ chỉnh sửa
        private void EnterEditMode()
        {
            _pendingNewImagePath = null;
            _removeExistingImage = false;
            _txtEditCaption.Text = _post.Caption ?? "";

            switch ((_post.Privacy ?? "public").ToLowerInvariant())
            {
                case "friends": _cboEditPrivacy.SelectedIndex = 1; break;
                case "private": _cboEditPrivacy.SelectedIndex = 2; break;
                default: _cboEditPrivacy.SelectedIndex = 0; break;
            }

            _btnRemovePhoto.Visible = !string.IsNullOrWhiteSpace(_post.ImageUrl);
            _pnlEditor.Visible = true;
            RefreshLayoutAndStats();
            _txtEditCaption.Focus();
        }

        // Thoát chế độ chỉnh sửa và khôi phục lại ảnh gốc của bài viết (nếu người dùng bấm Hủy)
        private async Task ExitEditModeAsync()
        {
            _pnlEditor.Visible = false;
            _pendingNewImagePath = null;
            _removeExistingImage = false;
            DisposeOwnedPostImage();

            if (!string.IsNullOrWhiteSpace(_post.ImageUrl))
            {
                try
                {
                    Image img = await SupabaseHomeService.LoadImageFromUrlAsync(_post.ImageUrl);
                    if (img != null && !IsDisposed)
                    {
                        picPostImage.Image = img;
                        _hasOwnedPostImage = true;
                    }
                }
                catch { }
            }
            else
            {
                picPostImage.Image = null;
            }

            RefreshLayoutAndStats();
        }

        // Lưu thông tin bài viết sau khi chỉnh sửa lên Supabase
        private async Task SaveEditedPostAsync(Button btnSave)
        {
            string newCaption = _txtEditCaption.Text.Trim();
            string newPrivacy = _cboEditPrivacy.SelectedIndex == 1 ? "friends"
                              : (_cboEditPrivacy.SelectedIndex == 2 ? "private" : "public");

            bool willHaveImage = !_removeExistingImage &&
                                 (!string.IsNullOrWhiteSpace(_post.ImageUrl) || !string.IsNullOrEmpty(_pendingNewImagePath));

            if (string.IsNullOrWhiteSpace(newCaption) && !willHaveImage)
            {
                MessageBox.Show("Bài viết không có ảnh thì nội dung không được để trống!", "Thông báo");
                return;
            }

            btnSave.Enabled = false;
            btnSave.Text = "Đang lưu...";
            try
            {
                string finalImageUrl = _removeExistingImage ? null : _post.ImageUrl;
                if (!string.IsNullOrEmpty(_pendingNewImagePath))
                    finalImageUrl = await SupabaseHomeService.UploadMediaAsync(_pendingNewImagePath, "posts");

                await SupabaseHomeService.UpdatePostFullAsync(_post.Id, newCaption, finalImageUrl, newPrivacy);

                _post.Caption = newCaption;
                _post.ImageUrl = finalImageUrl;
                _post.Privacy = newPrivacy;
                await ExitEditModeAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi sửa bài viết", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnSave.Enabled = true;
                btnSave.Text = "Lưu thay đổi";
            }
        }

        // Xóa bài viết trên Supabase và báo HomeControl gỡ thẻ khỏi giao diện
        private async Task HandleDeletePostAsync()
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa bài viết này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                await SupabaseHomeService.DeletePostAsync(_post.Id);
                PostRemoved?.Invoke(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không thể xóa bài viết", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Xử lý nhấn nút Thích theo kỹ thuật Optimistic UI (cập nhật giao diện ngay, lỗi thì hoàn tác)
        private async Task HandleLikeClickAsync()
        {
            if (_post == null || _isTogglingLike) return;
            _isTogglingLike = true;

            // Lưu trạng thái cũ để khôi phục nếu gọi API lỗi
            bool prevLiked = _post.IsLiked;
            int prevCount = _post.LikeCount;

            // Cập nhật giao diện ngay lập tức để tạo cảm giác phản hồi tức thì
            _post.IsLiked = !_post.IsLiked;
            _post.LikeCount += _post.IsLiked ? 1 : -1;
            RefreshLayoutAndStats();

            try
            {
                ToggleLikeResult res = await SupabaseHomeService.ToggleLikeAsync(_post.Id);
                if (res != null && !IsDisposed)
                {
                    _post.IsLiked = res.IsLiked;
                    _post.LikeCount = res.LikeCount;
                    RefreshLayoutAndStats();
                }
            }
            catch
            {
                // Hoàn tác trạng thái nếu thất bại
                _post.IsLiked = prevLiked;
                _post.LikeCount = prevCount;
                if (!IsDisposed) RefreshLayoutAndStats();
            }
            finally
            {
                _isTogglingLike = false;
            }
        }

        // Phát sự kiện yêu cầu mở hộp thoại bình luận
        private void HandleCommentClick()
        {
            if (_post == null) return;
            CommentClicked?.Invoke(_post, () => RefreshLayoutAndStats());
        }
    }
}
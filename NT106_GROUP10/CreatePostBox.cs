using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class CreatePostBox : UserControl
    {
        private string _selectedImagePath;
        private string _placeholder = "Bạn đang nghĩ gì thế?";
        private readonly ComboBox _cboPrivacy;
        private bool _isPosting = false;

        public event Func<Task> PostCreated;

        public CreatePostBox()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            UiHelper.StyleCard(this, radius: 12, borderHex: "#CED0D4");
            UiHelper.StyleCard(pnlInputWrap, radius: 18, borderHex: "#F0F2F5");
            UiHelper.StyleCircularAvatar(picMyAvatar);

            _cboPrivacy = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                BackColor = ColorTranslator.FromHtml("#E4E6EB"),
                ForeColor = Color.FromArgb(5, 5, 5),
                FlatStyle = FlatStyle.Flat,
                Location = new Point(292, 81),
                Size = new Size(134, 28),
                Cursor = Cursors.Hand
            };
            _cboPrivacy.Items.AddRange(new object[] { "🌐 Công khai", "👥 Bạn bè", "🔒 Chỉ mình tôi" });
            _cboPrivacy.SelectedIndex = 0;
            this.Controls.Add(_cboPrivacy);

            this.Paint += (s, e) =>
            {
                int lineY = picPreview.Visible ? 266 : 68;
                using (var pen = new Pen(ColorTranslator.FromHtml("#E4E6EB"), 1f))
                    e.Graphics.DrawLine(pen, 16, lineY, this.Width - 16, lineY);
            };

            txtCaption.GotFocus += (s, e) =>
            {
                if (txtCaption.Text == _placeholder)
                {
                    txtCaption.Text = "";
                    txtCaption.ForeColor = Color.FromArgb(5, 5, 5);
                }
            };
            txtCaption.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtCaption.Text))
                {
                    txtCaption.Text = _placeholder;
                    txtCaption.ForeColor = Color.FromArgb(101, 103, 107);
                }
            };

            btnPickImage.Click += BtnPickImage_Click;
            btnRemoveImage.Click += (s, e) => ToggleImagePreview(null);
            btnPost.Click += async (s, e) => await HandlePostAsync();
        }

        private string GetSelectedPrivacyCode()
        {
            switch (_cboPrivacy.SelectedIndex)
            {
                case 1: return "friends";
                case 2: return "private";
                default: return "public";
            }
        }

        public async Task LoadMyProfileAsync()
        {
            string name = !string.IsNullOrWhiteSpace(UserSession.DisplayName) ? UserSession.DisplayName : UserSession.Username;
            if (!string.IsNullOrWhiteSpace(name))
            {
                bool wasPlaceholder = (txtCaption.Text == _placeholder);
                _placeholder = $"{name} ơi, bạn đang nghĩ gì thế?";
                if (wasPlaceholder) txtCaption.Text = _placeholder;
            }

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(UserSession.AvatarUrl);
            if (avatar != null && !IsDisposed) picMyAvatar.Image = avatar;
        }

        private void BtnPickImage_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Hình ảnh (*.jpg;*.jpeg;*.png;*.webp)|*.jpg;*.jpeg;*.png;*.webp";
                if (ofd.ShowDialog() == DialogResult.OK)
                    ToggleImagePreview(ofd.FileName);
            }
        }

        private void ToggleImagePreview(string filePath)
        {
            picPreview.Image?.Dispose();
            picPreview.Image = null;
            _selectedImagePath = filePath;

            bool hasImage = !string.IsNullOrEmpty(filePath);
            if (hasImage)
            {
                using (var ms = new MemoryStream(File.ReadAllBytes(filePath)))
                    picPreview.Image = Image.FromStream(ms);
            }

            picPreview.Visible = hasImage;
            btnRemoveImage.Visible = hasImage;

            int barTop = hasImage ? 276 : 78;
            btnPickImage.Top = barTop;
            btnRemoveImage.Top = barTop;
            _cboPrivacy.Top = barTop + 3;
            btnPost.Top = barTop;
            this.Height = hasImage ? 322 : 124;
            this.Invalidate();
        }

        private async Task HandlePostAsync()
        {
            if (_isPosting) return;

            string caption = txtCaption.Text == _placeholder ? "" : txtCaption.Text.Trim();
            if (string.IsNullOrWhiteSpace(caption) && string.IsNullOrEmpty(_selectedImagePath))
            {
                MessageBox.Show("Hãy nhập nội dung hoặc chọn ảnh để đăng nhé!", "Thông báo");
                return;
            }

            _isPosting = true;
            btnPost.Text = "Đang đăng...";
            btnPost.BackColor = ColorTranslator.FromHtml("#60A5FA");
            try
            {
                string imageUrl = !string.IsNullOrEmpty(_selectedImagePath)
                    ? await SupabaseHomeService.UploadMediaAsync(_selectedImagePath, "posts")
                    : null;

                await SupabaseHomeService.CreatePostAsync(caption, imageUrl, GetSelectedPrivacyCode());

                txtCaption.Text = _placeholder;
                txtCaption.ForeColor = Color.FromArgb(101, 103, 107);
                _cboPrivacy.SelectedIndex = 0;
                ToggleImagePreview(null);

                if (PostCreated != null) await PostCreated.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng bài", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isPosting = false;
                btnPost.Text = "Đăng";
                btnPost.BackColor = ColorTranslator.FromHtml("#0866FF");
            }
        }
    }
}
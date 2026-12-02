using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class CreatePostBox : UserControl
    {
        private string _selectedImagePath;
        private string _placeholder = "Bạn đang nghĩ gì thế?";
        private ComboBox _cboPrivacy;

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
            _cboPrivacy.Items.AddRange(new object[]
            {
                "🌐 Công khai",
                "👥 Bạn bè",
                "🔒 Chỉ mình tôi"
            });
            _cboPrivacy.SelectedIndex = 0;
            this.Controls.Add(_cboPrivacy);

            this.Paint += (s, e) =>
            {
                int lineY = picPreview.Visible ? 266 : 68;
                using (var pen = new Pen(ColorTranslator.FromHtml("#E4E6EB"), 1f))
                {
                    e.Graphics.DrawLine(pen, 16, lineY, this.Width - 16, lineY);
                }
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
            btnRemoveImage.Click += (s, e) => ClearSelectedImage();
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
                {
                    _selectedImagePath = ofd.FileName;
                    picPreview.Image = Image.FromFile(_selectedImagePath);
                    picPreview.Visible = true;
                    btnRemoveImage.Visible = true;

                    btnPickImage.Top = 276;
                    btnRemoveImage.Top = 276;
                    _cboPrivacy.Top = 279;
                    btnPost.Top = 276;
                    this.Height = 322;
                    this.Invalidate();
                }
            }
        }

        private void ClearSelectedImage()
        {
            _selectedImagePath = null;
            picPreview.Image?.Dispose();
            picPreview.Image = null;
            picPreview.Visible = false;
            btnRemoveImage.Visible = false;

            btnPickImage.Top = 78;
            btnRemoveImage.Top = 78;
            _cboPrivacy.Top = 81;
            btnPost.Top = 78;
            this.Height = 124;
            this.Invalidate();
        }

        private async Task HandlePostAsync()
        {
            string caption = txtCaption.Text == _placeholder ? "" : txtCaption.Text.Trim();
            if (string.IsNullOrWhiteSpace(caption) && string.IsNullOrEmpty(_selectedImagePath))
            {
                MessageBox.Show("Hãy nhập nội dung hoặc chọn ảnh để đăng nhé!", "Thông báo");
                return;
            }

            btnPost.Enabled = false;
            btnPost.Text = "Đang đăng...";
            try
            {
                string imageUrl = null;
                if (!string.IsNullOrEmpty(_selectedImagePath))
                    imageUrl = await SupabaseHomeService.UploadMediaAsync(_selectedImagePath, "posts");

                await SupabaseHomeService.CreatePostAsync(caption, imageUrl, GetSelectedPrivacyCode());

                txtCaption.Text = _placeholder;
                txtCaption.ForeColor = Color.FromArgb(101, 103, 107);
                _cboPrivacy.SelectedIndex = 0;
                ClearSelectedImage();

                if (PostCreated != null) await PostCreated.Invoke();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi đăng bài", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnPost.Enabled = true;
                btnPost.Text = "Đăng";
            }
        }
    }
}
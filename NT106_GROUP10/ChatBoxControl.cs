using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ChatBoxControl : UserControl
    {
        private const int MIN_TEXT_HEIGHT = 24;   // Cao 1 dòng chữ
        private const int MAX_TEXT_HEIGHT = 110;  // Cao tối đa ~5 dòng rồi hiện thanh cuộn
        private const int INPUT_PADDING_V = 26;   // 50 - 24 = 26px đệm trong pnlInputBox
        private const int BOTTOM_PADDING_V = 35;  // 85 - 50 = 35px đệm trong pnlChatBottom

        public event Action<string> OnSendTextClicked;
        public event Action OnImageClicked;
        public event Action OnFileClicked;
        public event Action OnVoiceClicked;
        public event Action OnCallClicked;
        public event Action OnVideoCallClicked;
        public event Action OnInfoClicked;

        public ChatBoxControl()
        {
            InitializeComponent();
            SetupChatBoxUI();
        }

        private void SetupChatBoxUI()
        {
            this.BackColor = Color.White;
            flpMessages.BackColor = Color.White;

            // Bo tròn avatar và vẽ khung nhập viên thuốc có viền mảnh
            MakeCircular(picAvartar);
            pnlInputBox.BackColor = Color.White;
            txtMessage.BackColor = Color.White;

            MessengerControl.ApplyRoundedRegion(pnlInputBox, 25);
            pnlInputBox.Resize += (s, e) => MessengerControl.ApplyRoundedRegion(pnlInputBox, 25);
            pnlInputBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (Pen borderPen = new Pen(Color.FromArgb(219, 219, 219), 1.2f))
                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = 25, d = r * 2;
                    Rectangle rect = new Rectangle(0, 0, pnlInputBox.Width - 1, pnlInputBox.Height - 1);
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    e.Graphics.DrawPath(borderPen, path);
                }
            };

            // Cấu hình ô nhập tự giãn chiều cao & khóa nút Gửi khi trống
            txtMessage.Multiline = true;
            txtMessage.WordWrap = true;
            txtMessage.ScrollBars = ScrollBars.None;
            txtMessage.Text = "Tin nhắn...";
            txtMessage.ForeColor = Color.Gray;
            UpdateSendButtonState(false);

            txtMessage.Enter += (s, e) =>
            {
                if (txtMessage.Text == "Tin nhắn...")
                {
                    txtMessage.Text = "";
                    txtMessage.ForeColor = Color.Black;
                }
            };

            txtMessage.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtMessage.Text))
                {
                    txtMessage.Text = "Tin nhắn...";
                    txtMessage.ForeColor = Color.Gray;
                    UpdateSendButtonState(false);
                    AdjustInputHeight();
                }
            };

            txtMessage.TextChanged += (s, e) =>
            {
                bool isPlaceholder = txtMessage.Text == "Tin nhắn...";
                bool hasText = !string.IsNullOrWhiteSpace(txtMessage.Text) && !isPlaceholder;
                UpdateSendButtonState(hasText);
                AdjustInputHeight();
            };

            // Sự kiện gửi tin nhắn (Enter để gửi, Shift + Enter để xuống dòng)
            btnSend.Click += (s, e) => TriggerSendText();
            txtMessage.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    if (btnSend.Enabled) TriggerSendText();
                }
            };

            // Gắn sự kiện cho các nút chức năng
            btnImage.Click += (s, e) => OnImageClicked?.Invoke();
            btnFile.Click += (s, e) => OnFileClicked?.Invoke();
            btnVoice.Click += (s, e) => OnVoiceClicked?.Invoke();
            picCall.Click += (s, e) => OnCallClicked?.Invoke();
            picVideoCall.Click += (s, e) => OnVideoCallClicked?.Invoke();
            picInfor.Click += (s, e) => OnInfoClicked?.Invoke();
        }

        private void AdjustInputHeight()
        {
            string textToMeasure = string.IsNullOrEmpty(txtMessage.Text) ? "A" : txtMessage.Text;
            Size textSize = TextRenderer.MeasureText(
                textToMeasure + " ",
                txtMessage.Font,
                new Size(txtMessage.Width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl
            );

            int targetTextHeight = Math.Max(MIN_TEXT_HEIGHT, Math.Min(MAX_TEXT_HEIGHT, textSize.Height + 2));
            txtMessage.ScrollBars = textSize.Height > MAX_TEXT_HEIGHT ? ScrollBars.Vertical : ScrollBars.None;

            txtMessage.Height = targetTextHeight;
            pnlInputBox.Height = targetTextHeight + INPUT_PADDING_V;
            pnlChatBottom.Height = pnlInputBox.Height + BOTTOM_PADDING_V;
            pnlInputBox.Top = (pnlChatBottom.Height - pnlInputBox.Height) / 2;
        }

        private void UpdateSendButtonState(bool canSend)
        {
            btnSend.Enabled = canSend;
            btnSend.Cursor = canSend ? Cursors.Hand : Cursors.Default;
        }

        private void TriggerSendText()
        {
            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrEmpty(msg) || msg == "Tin nhắn...") return;

            OnSendTextClicked?.Invoke(msg);
            txtMessage.Clear();
            txtMessage.Focus();
            UpdateSendButtonState(false);
            AdjustInputHeight();
        }

        public void SetReceiverInfo(string displayName, string username, string activeStatus, bool isOnline, Image avatar = null)
        {
            lblDisplayname.Text = displayName;
            lblUsername.Text = username.StartsWith("@") ? username : "@" + username;
            lblStatus.Text = isOnline ? "● Đang hoạt động" : activeStatus;
            lblStatus.ForeColor = isOnline ? Color.FromArgb(49, 162, 76) : Color.Gray;

            if (avatar != null)
                picAvartar.Image = avatar;
        }

        private void MakeCircular(PictureBox pic)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pic.Width, pic.Height);
            pic.Region = new Region(path);
        }
    }
}
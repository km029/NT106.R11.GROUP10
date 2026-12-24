using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ChatBoxControl : UserControl
    {
        private const int MIN_TEXT_HEIGHT = 24;   // Cao 1 dòng chữ
        private const int MAX_TEXT_HEIGHT = 110;  // Cao tối đa ~5 dòng rồi hiện thanh cuộn
        private const int INPUT_PADDING_V = 26;   // 50 - 24 = 26px đệm trong pnlInputBox
        private const int BOTTOM_PADDING_V = 35;  // 85 - 50 = 35px đệm trong pnlChatBottom



        private const long MAX_MEDIA_SIZE_BYTES = 100L * 1024 * 1024; // Cho chọn file gốc tối đa 100MB
        private const long MAX_COMPRESSED_SIZE_BYTES = 25L * 1024 * 1024; // Sau khi nén tối đa 25MB
        private const string MEDIA_PACKET_PREFIX = "__MEDIA__|";

        private readonly Color _themeBlue = Color.FromArgb(0, 149, 246);

        private string _currentPartnerId; // Lưu user_id của người đang chat cùng
        private readonly List<MessageBubbleControl> _bubbles = new List<MessageBubbleControl>(); // Danh sách bong bóng đang hiển thị
        private bool _isSending; // Chống bấm gửi liên tục 2 lần gây trùng tin
        private bool _isAdjustingInput; // Chống đệ quy khi tự căn chiều cao khung nhập
        private int _lastInputBoxWidth; // Lưu chiều rộng cũ của pnlInputBox để chỉ tính lại chiều cao khi đổi chiều rộng

        // Khai báo bộ ghi âm và thanh trạng thái ghi âm
        private readonly ChatVoiceRecorder _voiceRecorder = new ChatVoiceRecorder();
        private Image _normalVoiceIcon;
        private Image _recordingVoiceIcon;
        private Panel _pnlRecordingBar;
        private Label _lblRecordingTime;
        private Timer _recordUiTimer;
        private bool _recordDotVisible = true;

        // Giữ tham chiếu riêng tới bản sao ảnh đại diện do ChatBox tạo ra để giải phóng đúng lúc,
        // tránh Dispose() nhầm ảnh mặc định của Designer
        private Image _ownedAvatarImage;
        public string CurrentPartnerId => _currentPartnerId; // Cho phép MessengerControl đọc xem đang mở chat với ai

        private MessageBubbleControl _lastStatusBubble; // biến lưu tin nhắn cuối cùng để hiện đã gửi, đã  xem...



        public event Action<string> OnSendTextClicked;

        // Báo lên MessengerControl khi tin nhắn cuối thay đổi (gửi ảnh/video hoặc thu hồi)
        public event Action<string, string, bool, DateTime?> OnLastMessageChanged;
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
            TcpChatClient.OnPacketReceived += HandleIncomingPacket; // Lắng nghe gói tin real-time (CHAT_MSG, SEEN, RECALL) từ TCP Server
            this.Disposed += (s, e) =>
            {
                TcpChatClient.OnPacketReceived -= HandleIncomingPacket; // Hủy đăng ký sự kiện khi đóng control để tránh rò rỉ bộ nhớ / lỗi gọi lại
                _recordUiTimer?.Stop();
                _recordUiTimer?.Dispose();
                if (_voiceRecorder.IsRecording)
                    _voiceRecorder.Cancel();
                if (btnVoice != null && !btnVoice.IsDisposed && btnVoice.Image == _recordingVoiceIcon)
                    btnVoice.Image = _normalVoiceIcon;
                _recordingVoiceIcon?.Dispose();
                if (picAvartar != null && !picAvartar.IsDisposed && picAvartar.Image == _ownedAvatarImage)
                    picAvartar.Image = null;
                _ownedAvatarImage?.Dispose();
                _ownedAvatarImage = null;
            };
            flpMessages.Resize += (s, e) => ResizeAllBubbles(); // Tự căn lại chiều rộng bong bóng khi người dùng kéo rộng/hẹp cửa sổ
        }

        private void SetupChatBoxUI()
        {
            // Tô màu xanh chủ đề #0095F6 cho toàn bộ 7 nút icon
            picCall.Image = TintImage(picCall.Image, _themeBlue);
            picVideoCall.Image = TintImage(picVideoCall.Image, _themeBlue);
            picInfor.Image = TintImage(picInfor.Image, _themeBlue);
            btnFile.Image = TintImage(btnFile.Image, _themeBlue);
            btnImage.Image = TintImage(btnImage.Image, _themeBlue);
            btnVoice.Image = TintImage(btnVoice.Image, _themeBlue);
            _normalVoiceIcon = btnVoice.Image; // Lưu icon gốc: nhấn khi bình thường để bắt đầu ghi âm, nhấn icon đỏ để hủy ghi âm
            _recordingVoiceIcon = TintImage(_normalVoiceIcon, Color.Crimson);
            btnSend.Image = TintImage(btnSend.Image, _themeBlue);
            this.BackColor = Color.White;
            flpMessages.BackColor = Color.White;

            //  Bo tròn avatar và vẽ khung nhập viên thuốc có viền mảnh
            MakeCircular(picAvartar);
            pnlInputBox.BackColor = Color.White;
            txtMessage.BackColor = Color.White;


            _lastInputBoxWidth = pnlInputBox.Width; // lưu chiều rộng

            MessengerControl.ApplyRoundedRegion(pnlInputBox, 25);
            pnlInputBox.Resize += (s, e) =>
            {
                int r = Math.Min(25, pnlInputBox.Height / 2);
                MessengerControl.ApplyRoundedRegion(pnlInputBox, r);
                AdjustRecordingBarLayout();
                // Chỉ tính lại chiều cao ô nhập khi người dùng kéo rộng/hẹp cửa sổ (tránh chạy lặp khi tự đổi Height)
                if (!_isAdjustingInput && pnlInputBox.Width != _lastInputBoxWidth)
                {
                    _lastInputBoxWidth = pnlInputBox.Width;
                    AdjustInputHeight();
                }

                pnlInputBox.Invalidate(); // Xóa viền cũ và vẽ lại viền mới ngay khi đổi chiều cao
            };
            pnlInputBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color borderColor = _voiceRecorder.IsRecording
                    ? Color.Crimson
                    : (txtMessage.Focused ? _themeBlue : Color.FromArgb(219, 219, 219));
                using (Pen borderPen = new Pen(borderColor, 1.3f))
                using (GraphicsPath path = new GraphicsPath())
                {
                    int r = Math.Min(25, pnlInputBox.Height / 2);
                    int d = r * 2;
                    Rectangle rect = new Rectangle(1, 1, pnlInputBox.Width - 3, pnlInputBox.Height - 3);
                    path.AddArc(rect.X, rect.Y, d, d, 180, 90);
                    path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
                    path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
                    path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    e.Graphics.DrawPath(borderPen, path);
                }
            };

            // Thanh trạng thái "● Đang ghi âm... 00:00" nằm ngay trong khung nhập (bấm nút gửi để gửi, bấm micro đỏ để hủy)
            _pnlRecordingBar = new Panel
            {
                BackColor = Color.Transparent,
                Visible = false
            };

            _lblRecordingTime = new Label
            {
                Text = "● Đang ghi âm... 00:00",
                ForeColor = Color.Crimson,
                Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
                AutoSize = true
            };

            _pnlRecordingBar.Controls.Add(_lblRecordingTime);
            pnlInputBox.Controls.Add(_pnlRecordingBar);
            AdjustRecordingBarLayout();

            _recordUiTimer = new Timer { Interval = 500 };
            _recordUiTimer.Tick += (s, e) =>
            {
                if (!_voiceRecorder.IsRecording) return;
                _recordDotVisible = !_recordDotVisible;
                TimeSpan elapsed = DateTime.Now - _voiceRecorder.StartedAt;
                string dot = _recordDotVisible ? "●" : "○";
                _lblRecordingTime.Text = $"{dot} Đang ghi âm... {(int)elapsed.TotalMinutes:00}:{elapsed.Seconds:00}";
            };




            txtMessage.Text = "Tin nhắn...";
            txtMessage.ForeColor = Color.Gray;


            txtMessage.Enter += (s, e) =>
            {
                if (txtMessage.Text == "Tin nhắn...")
                {
                    txtMessage.Text = "";
                    txtMessage.ForeColor = Color.Black;
                }
                pnlInputBox.Invalidate();
            };

            txtMessage.Leave += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtMessage.Text))
                {
                    txtMessage.Text = "Tin nhắn...";
                    txtMessage.ForeColor = Color.Gray;

                    AdjustInputHeight();
                }
                pnlInputBox.Invalidate();
            };

            txtMessage.TextChanged += (s, e) =>
            {
                AdjustInputHeight();
            };

            // Căn chỉnh khung nhập chuẩn ngay từ lúc khởi tạo
            AdjustInputHeight();

            // Sự kiện gửi tin nhắn: đang ghi âm thì gửi tin nhắn thoại, ngược lại gửi tin chữ (Enter để gửi, Shift + Enter để xuống dòng)
            btnSend.Click += async (s, e) =>
            {
                if (_voiceRecorder.IsRecording)
                {
                    await StopAndSendVoiceRecordingAsync();
                    return;
                }
                await TriggerSendTextAsync();
            };
            txtMessage.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    await TriggerSendTextAsync();
                }
            };

            // Gắn sự kiện cho các nút chức năng (nút ảnh hỗ trợ chọn gửi cả ảnh và video)
            btnImage.Click += async (s, e) =>
            {
                OnImageClicked?.Invoke();
                await TriggerPickAndSendMediaAsync();
            };
            btnFile.Click += (s, e) => OnFileClicked?.Invoke();
            btnVoice.Click += (s, e) =>
            {
                OnVoiceClicked?.Invoke();
                ToggleVoiceRecording();
            };
            picCall.Click += (s, e) => OnCallClicked?.Invoke();
            picVideoCall.Click += (s, e) => OnVideoCallClicked?.Invoke();
            picInfor.Click += (s, e) => OnInfoClicked?.Invoke();

            // Khi click ra vùng trống bên ngoài ô nhập thì bỏ focus -> tự kích hoạt txtMessage.Leave
            Control[] emptyAreas =
            {
                this,
                flpMessages,
                pnlChatHeader,
                pnlChatBottom,
                pnlHeaderLine,
                pnlHeaderLine1,
                pnlBottomLine,
                pnlBottomLine1,
                picAvartar,
                lblDisplayname,
                lblUsername,
                lblStatus
            };

            foreach (var area in emptyAreas)
            {
                area.MouseDown += (s, e) =>
                {
                    if (txtMessage.Focused)
                    {
                        // Chuyển focus ra khỏi txtMessage kèm reset ActiveControl ở Form cha để chắc chắn mất dấu nháy)
                        lblDisplayname.Focus();
                        Form parentForm = this.FindForm();
                        if (parentForm != null)
                            parentForm.ActiveControl = lblDisplayname;

                        // Nếu ô đang rỗng hoặc toàn dấu cách thì reset thẳng lại trạng thái ban đầu như bên btnBack
                        if (string.IsNullOrWhiteSpace(txtMessage.Text))
                        {
                            txtMessage.Text = "Tin nhắn...";
                            txtMessage.ForeColor = Color.Gray;
                            txtMessage.SelectionLength = 0; // Hủy bôi đen chữ

                        }

                        pnlInputBox.Invalidate(); // Vẽ lại viền xám
                    }
                };
            }
        }

        private void AdjustRecordingBarLayout()
        {
            if (_pnlRecordingBar == null) return;

            _pnlRecordingBar.Bounds = new Rectangle(
                4,
                4,
                Math.Max(10, pnlInputBox.Width - 8),
                Math.Max(10, pnlInputBox.Height - 8));

            if (_lblRecordingTime != null)
            {
                _lblRecordingTime.Left = 14;
                _lblRecordingTime.Top = (_pnlRecordingBar.Height - _lblRecordingTime.Height) / 2;
            }
        }

        private void SetRecordingUI(bool recording)
        {
            if (recording)
            {
                _recordDotVisible = true;
                _lblRecordingTime.Text = "● Đang ghi âm... 00:00";
                txtMessage.Visible = false;
                pnlInputBox.BackColor = Color.FromArgb(255, 240, 242);
                _pnlRecordingBar.Visible = true;
                _pnlRecordingBar.BringToFront();
                _isAdjustingInput = true;
                try
                {
                    ApplyInputBarHeights(MIN_TEXT_HEIGHT);
                    AdjustRecordingBarLayout();
                }
                finally
                {
                    _isAdjustingInput = false;
                }
                btnVoice.Image = _recordingVoiceIcon ?? _normalVoiceIcon;
                pnlInputBox.Invalidate();
                _recordUiTimer.Start();
            }
            else
            {
                _recordUiTimer.Stop();
                _pnlRecordingBar.Visible = false;
                pnlInputBox.BackColor = Color.White;
                txtMessage.Visible = true;
                btnVoice.Image = _normalVoiceIcon;
                AdjustInputHeight();
                pnlInputBox.Invalidate();
            }
        }

        private void CancelVoiceRecording()
        {
            _voiceRecorder.Cancel();
            SetRecordingUI(false);
        }

        //  Hàm đổi màu icon PNG nền trong suốt sang màu chủ đề
        private Image TintImage(Image src, Color color)
        {
            if (src == null) return null;
            Bitmap bmp = new Bitmap(src.Width, src.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                float r = color.R / 255f;
                float gr = color.G / 255f;
                float b = color.B / 255f;
                var colorMatrix = new System.Drawing.Imaging.ColorMatrix(new float[][]
                {
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 0, 0 },
            new float[] { 0, 0, 0, 1, 0 },
            new float[] { r, gr, b, 0, 1 }
                });
                using (var attrs = new System.Drawing.Imaging.ImageAttributes())
                {
                    attrs.SetColorMatrix(colorMatrix);
                    g.DrawImage(src, new Rectangle(0, 0, src.Width, src.Height),
                        0, 0, src.Width, src.Height, GraphicsUnit.Pixel, attrs);
                }
            }
            return bmp;
        }

        // Tự đo chiều cao văn bản, bật/tắt thanh cuộn và căn giữa txtMessage trong khung nhập
        private void AdjustInputHeight()
        {
            // Chặn chạy đệ quy hoặc lỗi null khi control chưa khởi tạo xong
            if (_isAdjustingInput || txtMessage == null || pnlInputBox == null || pnlChatBottom == null)
                return;

            _isAdjustingInput = true;
            try
            {
                // Đang ghi âm thì giữ khung nhập gọn 1 dòng và căn lại thanh trạng thái ghi âm
                if (_voiceRecorder.IsRecording)
                {
                    ApplyInputBarHeights(MIN_TEXT_HEIGHT);
                    AdjustRecordingBarLayout();
                    return;
                }

                // Cộng thêm "A" khi kết thúc bằng ký tự xuống dòng để MeasureText không bỏ sót dòng trống cuối
                string textToMeasure = string.IsNullOrEmpty(txtMessage.Text) ? "A" : txtMessage.Text;
                if (textToMeasure.EndsWith("\n") || textToMeasure.EndsWith("\r"))
                    textToMeasure += "A";

                // Chừa lề ngang 18px hai bên để chữ và thanh cuộn không chạm góc bo tròn của pnlInputBox
                int padX = 18;
                int textWidth = Math.Max(40, pnlInputBox.Width - padX * 2);
                TextFormatFlags flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;

                // Đo chiều cao văn bản theo chiều rộng khả dụng (trừ nhẹ 4px biên TextBox)
                Size textSize = TextRenderer.MeasureText(
                    textToMeasure,
                    txtMessage.Font,
                    new Size(Math.Max(20, textWidth - 4), int.MaxValue),
                    flags);

                // Nếu cao quá MAX_TEXT_HEIGHT thì trừ thêm bề rộng thanh cuộn dọc rồi đo lại để ngắt dòng chuẩn
                bool needScroll = textSize.Height > MAX_TEXT_HEIGHT;
                if (needScroll)
                {
                    int widthWithScroll = Math.Max(20, textWidth - SystemInformation.VerticalScrollBarWidth - 4);
                    textSize = TextRenderer.MeasureText(
                        textToMeasure,
                        txtMessage.Font,
                        new Size(widthWithScroll, int.MaxValue),
                        flags);
                }

                // Giới hạn chiều cao ô nhập trong khoảng [MIN_TEXT_HEIGHT, MAX_TEXT_HEIGHT]
                int targetTextHeight = Math.Max(MIN_TEXT_HEIGHT, Math.Min(MAX_TEXT_HEIGHT, textSize.Height + 4));
                ScrollBars targetScroll = needScroll ? ScrollBars.Vertical : ScrollBars.None;

                // Chỉ đổi ScrollBars khi trạng thái thay đổi; lưu và trả lại vị trí con trỏ để tránh nhảy caret về đầu
                if (txtMessage.ScrollBars != targetScroll)
                {
                    int selStart = txtMessage.SelectionStart;
                    int selLen = txtMessage.SelectionLength;
                    txtMessage.ScrollBars = targetScroll;
                    txtMessage.SelectionStart = Math.Min(selStart, txtMessage.TextLength);
                    txtMessage.SelectionLength = Math.Min(selLen, Math.Max(0, txtMessage.TextLength - txtMessage.SelectionStart));
                }

                ApplyInputBarHeights(targetTextHeight);

                // Đặt lại Bounds để txtMessage luôn căn giữa theo chiều dọc và giữ đúng lề ngang padX
                int textTop = (pnlInputBox.Height - targetTextHeight) / 2;
                txtMessage.Bounds = new Rectangle(padX, textTop, textWidth, targetTextHeight);

                // Cuộn theo con trỏ để luôn nhìn thấy dòng đang gõ khi đã hiện thanh cuộn
                if (needScroll && txtMessage.Focused)
                    txtMessage.ScrollToCaret();
            }
            finally
            {
                _isAdjustingInput = false;
            }
        }

        // Đồng bộ chiều cao pnlChatBottom, pnlInputBox, căn giữa theo chiều dọc và vẽ lại viền bo tròn
        private void ApplyInputBarHeights(int targetTextHeight)
        {
            int targetBoxHeight = targetTextHeight + INPUT_PADDING_V;
            int targetBottomHeight = targetBoxHeight + BOTTOM_PADDING_V;

            // Tạm dừng tính layout để tránh giật hình và đẩy control lệch vị trí khi đổi nhiều thuộc tính cùng lúc
            pnlChatBottom.SuspendLayout();
            try
            {
                if (pnlChatBottom.Height != targetBottomHeight)
                    pnlChatBottom.Height = targetBottomHeight;

                if (pnlInputBox.Height != targetBoxHeight)
                    pnlInputBox.Height = targetBoxHeight;

                int boxTop = (pnlChatBottom.Height - pnlInputBox.Height) / 2;
                if (pnlInputBox.Top != boxTop)
                    pnlInputBox.Top = boxTop;
            }
            finally
            {
                pnlChatBottom.ResumeLayout();
            }

            // Cập nhật lại vùng cắt bo tròn và ép vẽ lại viền khung nhập theo chiều cao mới
            int r = Math.Min(25, pnlInputBox.Height / 2);
            MessengerControl.ApplyRoundedRegion(pnlInputBox, r);
            pnlInputBox.Invalidate();
        }


        /// Mở cuộc trò chuyện với partnerId: tải lịch sử từ Supabase và báo Đã xem qua TCP

        public async Task OpenConversationAsync(string partnerId)
        {
            _currentPartnerId = partnerId;
            ClearMessages();

            if (string.IsNullOrWhiteSpace(partnerId))
                return;

            try
            {
                var messages = await SupabaseChatService.GetMessagesAsync(partnerId, 50);

                // Tránh trường hợp user chuyển nhanh sang người khác trong lúc đang tải
                if (_currentPartnerId != partnerId)
                    return;

                string myId = SupabaseAuthService.CurrentUserId;

                flpMessages.SuspendLayout();
                foreach (var msg in messages)
                {
                    bool isMine = msg.SenderId == myId;
                    AddBubbleControl(
                        msg.Id,
                        msg.Content,
                        isMine,
                        msg.IsSeen,
                        msg.CreatedAt,
                        null,
                        msg.MessageType,
                        msg.MediaUrl,
                        msg.FileName,
                        msg.FileSize);
                }
                RefreshStatusLabels();
                flpMessages.ResumeLayout();
                ScrollToBottom();

                bool hasUnseenFromPartner = messages.Any(m => m.SenderId == partnerId && !m.IsSeen);
                if (hasUnseenFromPartner)
                {
                    await SupabaseChatService.MarkAsSeenAsync(partnerId);
                    TcpChatClient.SendPacket(new SocketPacket
                    {
                        Type = "SEEN",
                        SenderId = myId,
                        ReceiverId = partnerId
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể tải tin nhắn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task TriggerSendTextAsync()
        {
            if (_isSending || _voiceRecorder.IsRecording) return;

            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(msg) || msg == "Tin nhắn...")
                return;

            if (string.IsNullOrWhiteSpace(_currentPartnerId))
            {
                OnSendTextClicked?.Invoke(msg);
                return;
            }

            _isSending = true;
            string tempId = "temp_" + Guid.NewGuid().ToString("N");
            var pendingBubble = AddBubbleControl(tempId, msg, true, false, DateTime.Now, MessageSendState.Sending);

            try
            {
                txtMessage.Clear();
                txtMessage.Focus();
                AdjustInputHeight();
                RefreshStatusLabels();
                ScrollToBottom();

                ChatMessageItem saved = await SupabaseChatService.SendMessageAsync(_currentPartnerId, msg);
                if (saved == null)
                {
                    pendingBubble.SetSendState(MessageSendState.Failed);
                    return;
                }

                pendingBubble.UpdateMessageId(saved.Id);
                pendingBubble.SetSendState(MessageSendState.Sent);
                RefreshStatusLabels();

                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "CHAT_MSG",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = _currentPartnerId,
                    MessageId = saved.Id,
                    Content = saved.Content,
                    CreatedAt = saved.CreatedAt.ToUniversalTime().ToString("o")
                });

                OnSendTextClicked?.Invoke(msg);
            }
            catch
            {
                if (!pendingBubble.IsDisposed)
                    pendingBubble.SetSendState(MessageSendState.Failed);
            }
            finally
            {
                _isSending = false;
            }
        }

        /// Chọn ảnh hoặc video (tối đa 100MB), tự nén, upload lên chat-media rồi gửi tin nhắn chỉ hiển thị media
        private async Task TriggerPickAndSendMediaAsync()
        {
            if (_isSending || _voiceRecorder.IsRecording || string.IsNullOrWhiteSpace(_currentPartnerId))
                return;

            string selectedPath;
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh hoặc video (tối đa 100MB)";
                ofd.Filter = "Ảnh & Video|*.jpg;*.jpeg;*.png;*.bmp;*.webp;*.mp4;*.mov;*.avi;*.mkv;*.wmv|Ảnh|*.jpg;*.jpeg;*.png;*.bmp;*.webp|Video|*.mp4;*.mov;*.avi;*.mkv;*.wmv";
                ofd.Multiselect = false;

                if (ofd.ShowDialog(this.FindForm()) != DialogResult.OK)
                    return;

                selectedPath = ofd.FileName;
            }

            var fileInfo = new FileInfo(selectedPath);
            if (!fileInfo.Exists)
                return;

            if (fileInfo.Length > MAX_MEDIA_SIZE_BYTES)
            {
                MessageBox.Show("Dung lượng file vượt quá giới hạn 100MB.", "Không thể gửi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ext = fileInfo.Extension.ToLowerInvariant();
            bool isVideo = ext == ".mp4" || ext == ".mov" || ext == ".avi" || ext == ".mkv" || ext == ".wmv";
            string messageType = isVideo ? "video" : "image";
            string contentType = isVideo ? "video/mp4" : "image/jpeg";
            string folder = isVideo ? "videos" : "images";

            _isSending = true;
            string tempId = "temp_" + Guid.NewGuid().ToString("N");
            string compressedPath = null;

            // Hiển thị xem trước ngay lập tức (ảnh chỉ hiện ảnh, video chỉ hiện khung phát video)
            var pendingBubble = AddBubbleControl(
                tempId,
                "",
                true,
                false,
                DateTime.Now,
                MessageSendState.Sending,
                messageType,
                selectedPath,
                fileInfo.Name,
                fileInfo.Length);

            RefreshStatusLabels();
            NotifyLastMessageChanged();
            ScrollToBottom();

            try
            {
                if (isVideo)
                {
                    compressedPath = await ChatVideoCompressor.CompressToTempMp4Async(selectedPath);
                }
                else
                {
                    compressedPath = await Task.Run(() => ChatImageCompressor.CompressToTempJpeg(selectedPath));
                }

                long compressedSize = new FileInfo(compressedPath).Length;
                if (compressedSize > MAX_COMPRESSED_SIZE_BYTES)
                {
                    RemoveBubbleControl(pendingBubble);
                    RefreshStatusLabels();
                    NotifyLastMessageChanged();
                    MessageBox.Show("Video sau khi nén vẫn vượt quá 25MB. Vui lòng chọn video ngắn hơn.",
                        "Không thể gửi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                string publicUrl = await SupabaseChatService.UploadMediaAsync(compressedPath, contentType, folder);

                ChatMessageItem saved = await SupabaseChatService.SendMediaMessageAsync(
                    _currentPartnerId,
                    messageType,
                    publicUrl,
                    fileInfo.Name,
                    compressedSize);

                if (saved == null)
                {
                    pendingBubble.SetSendState(MessageSendState.Failed);
                    return;
                }

                pendingBubble.UpdateMessageId(saved.Id);
                pendingBubble.UpdateMediaUrl(saved.MediaUrl);
                pendingBubble.SetSendState(MessageSendState.Sent);
                RefreshStatusLabels();
                OnSendTextClicked?.Invoke(isVideo ? "Đã gửi một video" : "Đã gửi một ảnh");

                // Đóng gói thông tin media vào Content để gửi real-time qua TCP mà không cần sửa server
                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "CHAT_MSG",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = _currentPartnerId,
                    MessageId = saved.Id,
                    Content = BuildMediaPacketContent(saved.MessageType, saved.MediaUrl, saved.FileName, saved.FileSize ?? compressedSize),
                    CreatedAt = saved.CreatedAt.ToUniversalTime().ToString("o")
                });
            }
            catch (Exception ex)
            {
                if (!pendingBubble.IsDisposed)
                    pendingBubble.SetSendState(MessageSendState.Failed);

                MessageBox.Show("Không thể gửi file phương tiện: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                // Xóa file tạm sau khi nén/upload để không rác ổ đĩa
                if (!string.IsNullOrWhiteSpace(compressedPath) && File.Exists(compressedPath))
                {
                    try { File.Delete(compressedPath); } catch { }
                }
                _isSending = false;
            }
        }

        // Bấm nút micro: chưa ghi âm -> bắt đầu ghi âm; đang ghi âm (micro đỏ) -> hủy ghi âm
        private void ToggleVoiceRecording()
        {
            if (string.IsNullOrWhiteSpace(_currentPartnerId))
                return;

            // Lần bấm 1: Bắt đầu ghi âm (hiện thanh "● Đang ghi âm... 00:00", đổi icon micro sang màu đỏ)
            if (!_voiceRecorder.IsRecording)
            {
                if (_isSending)
                    return;

                if (!_voiceRecorder.Start())
                {
                    MessageBox.Show("Không tìm thấy micro hoặc không thể bắt đầu ghi âm.",
                        "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SetRecordingUI(true);
                return;
            }

            // Đang ghi âm mà bấm lại icon micro màu đỏ -> hủy bản ghi và khôi phục khung nhập
            CancelVoiceRecording();
        }

        // Dừng ghi âm, khôi phục khung nhập rồi upload và gửi tin nhắn thoại (được gọi khi bấm nút gửi trong lúc ghi âm)
        private async Task StopAndSendVoiceRecordingAsync()
        {
            if (!_voiceRecorder.IsRecording || _isSending || string.IsNullOrWhiteSpace(_currentPartnerId))
                return;

            string wavPath = _voiceRecorder.StopAndSave();
            SetRecordingUI(false);
            if (string.IsNullOrWhiteSpace(wavPath) || !File.Exists(wavPath))
                return;

            var fileInfo = new FileInfo(wavPath);
            if (fileInfo.Length > MAX_COMPRESSED_SIZE_BYTES)
            {
                try { File.Delete(wavPath); } catch { }
                MessageBox.Show("Đoạn ghi âm vượt quá giới hạn 25MB.", "Không thể gửi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _isSending = true;
            string tempId = "temp_" + Guid.NewGuid().ToString("N");
            var pendingBubble = AddBubbleControl(
                tempId, "", true, false, DateTime.Now,
                MessageSendState.Sending, "voice", wavPath, fileInfo.Name, fileInfo.Length);

            RefreshStatusLabels();
            NotifyLastMessageChanged();
            ScrollToBottom();

            try
            {
                string publicUrl = await SupabaseChatService.UploadMediaAsync(wavPath, "audio/wav", "voices");
                ChatMessageItem saved = await SupabaseChatService.SendMediaMessageAsync(
                    _currentPartnerId, "voice", publicUrl, fileInfo.Name, fileInfo.Length);

                if (saved == null)
                {
                    pendingBubble.SetSendState(MessageSendState.Failed);
                    return;
                }

                pendingBubble.UpdateMessageId(saved.Id);
                pendingBubble.UpdateMediaUrl(saved.MediaUrl);
                pendingBubble.SetSendState(MessageSendState.Sent);
                RefreshStatusLabels();
                NotifyLastMessageChanged();
                OnSendTextClicked?.Invoke("Đã gửi tin nhắn thoại");

                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "CHAT_MSG",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = _currentPartnerId,
                    MessageId = saved.Id,
                    Content = BuildMediaPacketContent("voice", saved.MediaUrl, saved.FileName, saved.FileSize ?? fileInfo.Length),
                    CreatedAt = saved.CreatedAt.ToUniversalTime().ToString("o")
                });
            }
            catch (Exception ex)
            {
                if (!pendingBubble.IsDisposed)
                    pendingBubble.SetSendState(MessageSendState.Failed);
                MessageBox.Show("Không thể gửi tin nhắn thoại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                try { File.Delete(wavPath); } catch { }
                _isSending = false;
            }
        }

        // ... Tính năng gọi, đang update
        public async Task SendMissedCallMessageAsync(bool isVideoCall = false)
        {
            if (string.IsNullOrWhiteSpace(_currentPartnerId))
                return;

            string text = isVideoCall ? "📹 Đã bỏ lỡ cuộc gọi video" : "📞 Đã bỏ lỡ cuộc gọi";

            try
            {
                ChatMessageItem saved = await SupabaseChatService.SendMediaMessageAsync(
                    _currentPartnerId, "missed_call", "", "", 0);

                // Nếu cần lưu đúng text, dùng SendMessageAsync hoặc thêm tham số content vào SendMediaMessageAsync
                if (saved == null) return;

                AddBubbleControl(saved.Id, text, true, false, saved.CreatedAt, MessageSendState.Sent, "missed_call");
                RefreshStatusLabels();
                NotifyLastMessageChanged();
                ScrollToBottom();
                OnSendTextClicked?.Invoke("Đã bỏ lỡ cuộc gọi");

                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "CHAT_MSG",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = _currentPartnerId,
                    MessageId = saved.Id,
                    Content = BuildMediaPacketContent("missed_call", "", text, 0),
                    CreatedAt = saved.CreatedAt.ToUniversalTime().ToString("o")
                });
            }
            catch
            {
            }
        }

        private static string BuildMediaPacketContent(string messageType, string mediaUrl, string fileName, long fileSize)
        {
            string safeName = (fileName ?? "").Replace("|", "_");
            return $"{MEDIA_PACKET_PREFIX}{messageType}|{mediaUrl}|{safeName}|{fileSize}";
        }

        private static bool TryParseMediaPacketContent(string rawContent, out string messageType, out string mediaUrl, out string fileName, out long? fileSize)
        {
            messageType = "text";
            mediaUrl = null;
            fileName = null;
            fileSize = null;

            if (string.IsNullOrEmpty(rawContent) || !rawContent.StartsWith(MEDIA_PACKET_PREFIX, StringComparison.Ordinal))
                return false;

            string payload = rawContent.Substring(MEDIA_PACKET_PREFIX.Length);
            string[] parts = payload.Split('|');
            if (parts.Length < 2)
                return false;

            messageType = parts[0];
            mediaUrl = parts[1];
            fileName = parts.Length >= 3 ? parts[2] : "";
            if (parts.Length >= 4 && long.TryParse(parts[3], out long parsedSize))
                fileSize = parsedSize;

            return true;
        }

        private void HandleIncomingPacket(SocketPacket packet)
        {
            if (packet == null || this.IsDisposed || !this.IsHandleCreated)
                return;

            if (packet.SenderId != _currentPartnerId)
                return;

            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => HandleIncomingPacket(packet)));
                return;
            }

            switch (packet.Type)
            {
                case "CHAT_MSG":
                    if (_bubbles.Any(b => b.MessageId == packet.MessageId))
                        return;

                    DateTime createdAt = DateTime.TryParse(packet.CreatedAt, out var dt) ? dt : DateTime.Now;

                    if (TryParseMediaPacketContent(packet.Content, out string msgType, out string mediaUrl, out string fileName, out long? fileSize))
                    {
                        AddBubbleControl(packet.MessageId, "", false, false, createdAt, null, msgType, mediaUrl, fileName, fileSize);
                    }
                    else
                    {
                        AddBubbleControl(packet.MessageId, packet.Content, false, false, createdAt);
                    }

                    RefreshStatusLabels();
                    NotifyLastMessageChanged();
                    ScrollToBottom();

                    // Chỉ báo Đã xem khi người dùng đang thật sự mở khung chat này
                    if (this.Visible)
                    {
                        _ = MarkSeenAndNotifyAsync(packet.SenderId);
                    }
                    break;

                case "SEEN":
                    foreach (var bubble in _bubbles.Where(b => b.IsMine && b.SendState == MessageSendState.Sent))
                    {
                        bubble.UpdateStatus(false, true);
                    }
                    RefreshStatusLabels();
                    break;

                case "RECALL":
                    var target = _bubbles.FirstOrDefault(b => b.MessageId == packet.MessageId);
                    if (target != null)
                    {
                        RemoveBubbleControl(target);
                        RefreshStatusLabels();
                        NotifyLastMessageChanged();
                    }
                    break;
            }
        }

        private async Task MarkSeenAndNotifyAsync(string partnerId)
        {
            try
            {
                await SupabaseChatService.MarkAsSeenAsync(partnerId);
                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "SEEN",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = partnerId
                });
            }
            catch
            {
            }
        }

        private async void HandleRecallRequested(MessageBubbleControl bubble)
        {
            if (bubble == null || !bubble.IsMine || string.IsNullOrWhiteSpace(bubble.MessageId))
                return;
            if (bubble.SendState == MessageSendState.Sending || bubble.SendState == MessageSendState.Failed)
                return;

            try
            {
                bool deleted = await SupabaseChatService.DeleteMessageAsync(bubble.MessageId);
                if (!deleted)
                {
                    MessageBox.Show("Không thể thu hồi tin nhắn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Nếu tin nhắn thu hồi là ảnh hoặc video thì xóa luôn file tương ứng trên Storage
                if (!string.IsNullOrWhiteSpace(bubble.MediaUrl))
                {
                    _ = SupabaseChatService.DeleteMediaByUrlAsync(bubble.MediaUrl);
                }

                string messageId = bubble.MessageId;
                RemoveBubbleControl(bubble);
                RefreshStatusLabels();
                NotifyLastMessageChanged();

                TcpChatClient.SendPacket(new SocketPacket
                {
                    Type = "RECALL",
                    SenderId = SupabaseAuthService.CurrentUserId,
                    ReceiverId = _currentPartnerId,
                    MessageId = messageId
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thu hồi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private MessageBubbleControl AddBubbleControl(
                    string messageId,
                    string content,
                    bool isMine,
                    bool isSeen,
                    DateTime createdAt,
                    MessageSendState? initialState = null,
                    string messageType = "text",
                    string mediaUrl = null,
                    string fileName = null,
                    long? fileSize = null)
        {
            var bubble = new MessageBubbleControl();
            bubble.BindData(
                messageId,
                content,
                isMine,
                isSeen,
                createdAt,
                GetBubbleContainerWidth(),
                false,
                initialState,
                messageType,
                mediaUrl,
                fileName,
                fileSize);
            bubble.RecallRequested += HandleRecallRequested;

            _bubbles.Add(bubble);
            flpMessages.Controls.Add(bubble);
            return bubble;
        }

        private void RemoveBubbleControl(MessageBubbleControl bubble)
        {
            if (bubble == _lastStatusBubble)
                _lastStatusBubble = null;

            bubble.RecallRequested -= HandleRecallRequested;
            _bubbles.Remove(bubble);
            flpMessages.Controls.Remove(bubble);
            bubble.Dispose();
        }

        private void ClearMessages()
        {
            _lastStatusBubble = null;

            foreach (var bubble in _bubbles)
            {
                bubble.RecallRequested -= HandleRecallRequested;
                bubble.Dispose();
            }
            _bubbles.Clear();
            flpMessages.Controls.Clear();
        }

        private void RefreshStatusLabels()
        {
            // 1. Ẩn nhãn "Đã gửi" / "Đã xem" ở bong bóng cũ (nhưng KHÔNG ẩn "Đang gửi..." hay "Không thể gửi")
            if (_lastStatusBubble != null && !_lastStatusBubble.IsDisposed)
            {
                if (_lastStatusBubble.SendState == MessageSendState.Sent ||
                    _lastStatusBubble.SendState == MessageSendState.Seen)
                {
                    _lastStatusBubble.HideStatus();
                }
                _lastStatusBubble = null;
            }

            if (_bubbles == null || _bubbles.Count == 0)
                return;

            // 2. Lấy đúng tin nhắn cuối cùng trong cuộc trò chuyện
            var lastMsg = _bubbles.Last();

            // 3. Nếu tin cuối cùng là của người kia -> không hiện "Đã xem" / "Đã gửi" nữa
            if (!lastMsg.IsMine)
                return;

            // 4. Chỉ hiện "Đã gửi" / "Đã xem" trên tin cuối cùng (nếu nó đã gửi thành công)
            if (lastMsg.SendState == MessageSendState.Sent ||
                lastMsg.SendState == MessageSendState.Seen)
            {
                lastMsg.ShowNormalStatus();
                _lastStatusBubble = lastMsg;
            }
        }

        private int GetBubbleContainerWidth()
        {
            int scrollbarWidth = SystemInformation.VerticalScrollBarWidth;
            return Math.Max(220, flpMessages.ClientSize.Width - scrollbarWidth - 6);
        }

        private void ResizeAllBubbles()
        {
            int w = GetBubbleContainerWidth();
            foreach (var bubble in _bubbles)
            {
                bubble.Width = w;
            }
        }

        private void ScrollToBottom()
        {
            if (_bubbles.Count > 0)
            {
                flpMessages.ScrollControlIntoView(_bubbles[_bubbles.Count - 1]);
            }
        }

        public void SetReceiverInfo(string displayName, string username, string activeStatus, bool isOnline, Image avatar = null)
        {
            lblDisplayname.Text = displayName;
            lblUsername.Text = username.StartsWith("@") ? username : "@" + username;
            lblStatus.Text = isOnline ? "● Đang hoạt động" : activeStatus;
            lblStatus.ForeColor = isOnline ? Color.FromArgb(49, 162, 76) : Color.Gray;

            if (avatar != null)
            {
                // Clone() để tạo bản sao độc lập với ContactItemControl,
                // tránh lỗi ArgumentException (GDI+) khi bên ContactItemControl tải xong ảnh mới và gọi oldAvatar?.Dispose()
                Image cloned = (Image)avatar.Clone();
                picAvartar.Image = cloned;

                // Giải phóng bản sao cũ (nếu trước đó ChatBox đã từng clone ảnh)
                _ownedAvatarImage?.Dispose();
                _ownedAvatarImage = cloned;
            }
        }

        private void MakeCircular(PictureBox pic)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(0, 0, pic.Width, pic.Height);
            pic.Region = new Region(path);
        }
        // Khi người dùng quay trở lại tab Tin Nhắn thì sẽ đánh dấu đã xem
        public async Task MarkCurrentAsSeenAsync()
        {
            if (string.IsNullOrWhiteSpace(_currentPartnerId))
                return;

            bool hasUnseenFromPartner = _bubbles.Any(b => !b.IsMine && !b.IsSeen);
            if (!hasUnseenFromPartner)
                return;

            foreach (var bubble in _bubbles.Where(b => !b.IsMine && !b.IsSeen))
            {
                bubble.UpdateStatus(false, true);
            }

            await MarkSeenAndNotifyAsync(_currentPartnerId);
        }
        private void NotifyLastMessageChanged()
        {
            var last = _bubbles.LastOrDefault();
            if (last == null)
            {
                OnLastMessageChanged?.Invoke(_currentPartnerId, null, false, null);
                return;
            }

            OnLastMessageChanged?.Invoke(_currentPartnerId, last.GetPreviewText(), last.IsMine, last.CreatedAt);
        }

    }
}
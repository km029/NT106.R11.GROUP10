using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace NT106_GROUP10
{
    public enum MessageSendState
    {
        Sending, // Đang gửi / đang upload ảnh, video
        Sent,    // Đã gửi thành công
        Seen,    // Đã xem
        Failed   // Không thể gửi (lỗi mạng / lỗi upload)
    }
    public partial class MessageBubbleControl : UserControl
    {
        [DllImport("winmm.dll", EntryPoint = "mciSendStringW", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr winHandle);

        private sealed class VoiceWavePanel : Panel
        {
            public VoiceWavePanel()
            {
                DoubleBuffered = true;
            }
        }

        // Giữ tham chiếu bong bóng đang phát để tự dừng khi người dùng bấm phát tin khác
        private static MessageBubbleControl _currentlyPlayingBubble;
        private static readonly int[] VoiceWavePattern = { 6, 12, 8, 16, 11, 20, 14, 9, 18, 12, 7, 15, 19, 10, 14, 8, 13, 17, 9, 11 };

        public string MessageId { get; private set; }
        public bool IsMine { get; private set; }
        public bool IsSeen { get; private set; }
        public MessageSendState SendState { get; private set; } // Trạng thái gửi hiện tại của riêng bong bóng này (Sending / Sent / Seen / Failed)

        // Thuộc tính mới phục vụ hiển thị và thu hồi tin nhắn ảnh/video
        public string MessageType { get; private set; } = "text";
        public string MediaUrl { get; private set; }
        public string FileName { get; private set; }
        public long? FileSize { get; private set; }

        public string GetPreviewText()
        {
            if (MessageType == "image") return "Đã gửi một ảnh";
            if (MessageType == "video") return "Đã gửi một video";
            if (MessageType == "voice") return "Đã gửi tin nhắn thoại";
            if (MessageType == "missed_call") return "Đã bỏ lỡ cuộc gọi";
            return lblText.Text ?? "";
        }

        // Màu xám cho trạng thái bình thường, màu đỏ khi gửi lỗi
        private static readonly Color NormalStatusColor = Color.FromArgb(142, 142, 142);
        private static readonly Color ErrorStatusColor = Color.Crimson;
        public DateTime CreatedAt { get; private set; }

        public event Action<MessageBubbleControl> RecallRequested;

        private static readonly Color MyBubbleColor = ColorTranslator.FromHtml("#3797F0");
        private static readonly Color OtherBubbleColor = ColorTranslator.FromHtml("#EFEFEF");
        private const int BubbleRadius = 18;
        private const int MaxBubbleWidth = 300;
        private const int MaxMediaWidth = 260;
        private const int MaxMediaHeight = 280;
        private const int VideoBoxWidth = 240;
        private const int VideoBoxHeight = 150;
        private const int VoiceBoxWidth = 220;
        private const int VoiceBoxHeight = 44;

        // HttpClient dùng chung để tải ảnh hiển thị trong bong bóng chat
        private static readonly HttpClient MediaHttp = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(30)
        };

        // Control hiển thị ảnh và khung phát video (tạo bằng code để không phải sửa Designer)
        private readonly PictureBox _picMedia;
        private readonly Panel _pnlVideo;

        private readonly VoiceWavePanel _pnlVoice;
        private bool _isPlayingVoice;
        private bool _isLoadingVoice;
        private int _voicePlayRequestId;
        private string _voiceAlias;
        private string _tempPlayPath;
        private Timer _voiceCheckTimer;
        private double _voiceProgress;
        private int _voicePosSec;
        private int _voiceTotalSec;
        private int _voiceTotalMs;
        private Size _loadedImageSize = new Size(MaxMediaWidth, 180);

        public MessageBubbleControl()
        {
            InitializeComponent();
            this.Margin = new Padding(0, 2, 0, 2);

            _picMedia = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(245, 245, 245),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _picMedia.Click += (s, e) => OpenMedia();
            this.Controls.Add(_picMedia);

            _pnlVideo = new Panel
            {
                Size = new Size(VideoBoxWidth, VideoBoxHeight),
                BackColor = Color.FromArgb(28, 28, 30),
                Cursor = Cursors.Hand,
                Visible = false
            };
            _pnlVideo.Paint += PnlVideo_Paint;
            _pnlVideo.Click += (s, e) => OpenMedia();
            this.Controls.Add(_pnlVideo);

            _pnlVoice = new VoiceWavePanel
            {
                Size = new Size(VoiceBoxWidth, VoiceBoxHeight),
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                Visible = false
            };
            _pnlVoice.Paint += PnlVoice_Paint;
            _pnlVoice.MouseClick += async (s, e) =>
            {
                if (e.Button == MouseButtons.Left)
                    await TogglePlayVoiceAsync();
            };
            this.Controls.Add(_pnlVoice);

            this.Resize += (s, e) => UpdateLayout();
            this.Disposed += (s, e) => StopVoicePlayback();
        }



        /// Gán dữ liệu ban đầu cho bong bóng. Hỗ trợ cả tin chữ (text), ảnh (image) và video (video).

        public void BindData(
            string messageId,
            string content,
            bool isMine,
            bool isSeen,
            DateTime createdAt,
            int containerWidth,
            bool showStatus = false,
            MessageSendState? initialState = null,
            string messageType = "text",
            string mediaUrl = null,
            string fileName = null,
            long? fileSize = null)
        {
            StopVoicePlayback();

            MessageId = messageId;
            IsMine = isMine;
            IsSeen = isSeen;
            CreatedAt = createdAt;
            MessageType = string.IsNullOrWhiteSpace(messageType) ? "text" : messageType.ToLowerInvariant();
            MediaUrl = mediaUrl;
            FileName = fileName;
            FileSize = fileSize;

            // Không truyền initialState thì tự suy ra từ cờ isSeen (khi tải lịch sử chat)
            SendState = initialState ?? (isSeen ? MessageSendState.Seen : MessageSendState.Sent);

            // Chỉ tin nhắn của mình mới có menu chuột phải "Thu hồi"
            ContextMenuStrip menu = isMine ? cmsMessage : null;
            pnlBubble.ContextMenuStrip = menu;
            lblText.ContextMenuStrip = menu;
            _picMedia.ContextMenuStrip = menu;
            _pnlVideo.ContextMenuStrip = menu;
            _pnlVoice.ContextMenuStrip = menu;


            if (MessageType == "image")
            {
                // Gửi ảnh thì chỉ hiện ảnh, ẩn hoàn toàn khung chữ
                pnlBubble.Visible = false;
                lblText.Visible = false;
                _pnlVideo.Visible = false;
                _picMedia.Visible = true;
                _pnlVoice.Visible = false;
                _ = LoadImageAsync(mediaUrl);
            }
            else if (MessageType == "video")
            {
                // Gửi video thì chỉ hiện khung phát video, ẩn hoàn toàn khung chữ
                pnlBubble.Visible = false;
                lblText.Visible = false;
                _picMedia.Visible = false;
                _pnlVideo.Visible = true;
                _pnlVoice.Visible = false;
            }
            else if (MessageType == "voice")
            {
                pnlBubble.Visible = false;
                lblText.Visible = false;
                _picMedia.Visible = false;
                _pnlVideo.Visible = false;
                _pnlVoice.Visible = true;
            }
            else if (MessageType == "missed_call")
            {
                _picMedia.Visible = false;
                _pnlVideo.Visible = false;
                _pnlVoice.Visible = false;
                pnlBubble.Visible = true;
                lblText.Visible = true;
                lblText.Text = string.IsNullOrWhiteSpace(content) ? "📞 Đã bỏ lỡ cuộc gọi" : content;
                lblText.ForeColor = isMine ? Color.White : Color.Crimson;
            }
            else
            {
                // Tin nhắn chữ bình thường
                _picMedia.Visible = false;
                _pnlVideo.Visible = false;
                _pnlVoice.Visible = false;
                pnlBubble.Visible = true;
                lblText.Visible = true;
                lblText.Text = content ?? "";
                lblText.ForeColor = isMine ? Color.White : Color.FromArgb(38, 38, 38);
            }

            ApplyStatusVisual(showStatus);

            this.Width = Math.Max(200, containerWidth);
            UpdateLayout();
        }

        /// Tải ảnh từ file local (xem trước khi đang gửi) hoặc từ URL công khai trên Supabase Storage
        private async Task LoadImageAsync(string source)
        {
            if (string.IsNullOrWhiteSpace(source))
                return;

            try
            {
                Image img = null;
                if (File.Exists(source))
                {
                    byte[] bytes = await Task.Run(() => File.ReadAllBytes(source));
                    using (var ms = new MemoryStream(bytes))
                    using (var temp = Image.FromStream(ms))
                    {
                        img = new Bitmap(temp);
                    }
                }
                else if (Uri.IsWellFormedUriString(source, UriKind.Absolute))
                {
                    byte[] bytes = await MediaHttp.GetByteArrayAsync(source);
                    using (var ms = new MemoryStream(bytes))
                    using (var temp = Image.FromStream(ms))
                    {
                        img = new Bitmap(temp);
                    }
                }

                if (img == null || this.IsDisposed || !this.IsHandleCreated)
                {
                    img?.Dispose();
                    return;
                }

                Image old = _picMedia.Image;
                _picMedia.Image = img;
                old?.Dispose();

                _loadedImageSize = img.Size;
                UpdateLayout();
            }
            catch
            {
                // Bỏ qua lỗi tải ảnh để không làm văng ứng dụng
            }
        }

        /// Mở ảnh hoặc video bằng trình xem / trình duyệt mặc định của máy
        private void OpenMedia()
        {
            if (string.IsNullOrWhiteSpace(MediaUrl))
                return;

            try
            {
                bool isVideo = MessageType == "video";
                using (var viewer = new MediaViewerForm(MediaUrl, isVideo))
                {
                    viewer.ShowDialog(this.FindForm());
                }
            }
            catch
            {
                MessageBox.Show("Không thể mở file phương tiện này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// Cập nhật URL thật từ Supabase sau khi upload xong (thay cho đường dẫn file tạm lúc đang gửi)
        public void UpdateMediaUrl(string newMediaUrl)
        {
            MediaUrl = newMediaUrl;
        }

        /// Cập nhật Đã xem / Đã gửi khi nhận gói SEEN (không ghi đè tin đang Sending hoặc Failed).

        public void UpdateStatus(bool showStatus, bool isSeen)
        {
            IsSeen = isSeen;
            if (SendState == MessageSendState.Sent || SendState == MessageSendState.Seen)
            {
                SendState = isSeen ? MessageSendState.Seen : MessageSendState.Sent;
            }

            ApplyStatusVisual(showStatus);
            UpdateLayout();
        }


        /// Cập nhật MessageId thật sau khi Supabase lưu thành công (thay cho tempId tạm).

        public void UpdateMessageId(string newMessageId)
        {
            MessageId = newMessageId;
        }


        /// Đổi trạng thái gửi của bong bóng và tự khóa nút Thu hồi nếu chưa gửi xong.

        public void SetSendState(MessageSendState state)
        {
            SendState = state;
            if (state == MessageSendState.Seen)
                IsSeen = true;
            else if (state == MessageSendState.Sent)
                IsSeen = false;

            // Chỉ cho thu hồi khi tin đã có ID thật trên Supabase
            itemRecall.Enabled = IsMine && (state == MessageSendState.Sent || state == MessageSendState.Seen);

            // Tin đang gửi hoặc lỗi thì luôn hiện nhãn ngay trên chính nó
            if (state == MessageSendState.Sending || state == MessageSendState.Failed)
            {
                ApplyStatusVisual(true);
                UpdateLayout();
            }
        }


        /// Ẩn nhãn "Đã gửi" / "Đã xem" cũ (giữ nguyên nếu đang là "Đang gửi..." hoặc "Không thể gửi").

        public void HideStatus()
        {
            if (SendState == MessageSendState.Sending || SendState == MessageSendState.Failed)
                return;

            lblStatus.Visible = false;
            UpdateLayout();
        }


        /// Hiện lại nhãn "Đã gửi" / "Đã xem" khi bong bóng này là tin nhắn cuối cùng của mình.

        public void ShowNormalStatus()
        {
            if (!IsMine) return;
            if (SendState != MessageSendState.Sent && SendState != MessageSendState.Seen)
                return;

            lblStatus.ForeColor = NormalStatusColor;
            lblStatus.Text = SendState == MessageSendState.Seen ? "Đã xem" : "Đã gửi";
            lblStatus.Visible = true;
            UpdateLayout();
        }

        /// Đồng bộ chữ, màu sắc, ẩn/hiện của lblStatus và nút Thu hồi theo SendState.
        private void ApplyStatusVisual(bool showStatus)
        {
            itemRecall.Enabled = IsMine && (SendState == MessageSendState.Sent || SendState == MessageSendState.Seen);

            if (!IsMine)
            {
                lblStatus.Visible = false;
                return;
            }

            if (SendState == MessageSendState.Sending)
            {
                lblStatus.ForeColor = NormalStatusColor;
                lblStatus.Text = "Đang gửi...";
                lblStatus.Visible = true;
                return;
            }

            if (SendState == MessageSendState.Failed)
            {
                lblStatus.ForeColor = ErrorStatusColor;
                lblStatus.Text = "Không thể gửi";
                lblStatus.Visible = true;
                return;
            }

            lblStatus.ForeColor = NormalStatusColor;
            lblStatus.Visible = showStatus;
            if (lblStatus.Visible)
                lblStatus.Text = SendState == MessageSendState.Seen ? "Đã xem" : "Đã gửi";
        }

        private void UpdateLayout()
        {
            int sideMargin = 10;
            int contentBottom = 0;

            if (MessageType == "image")
            {
                Size displaySize = CalculateMediaSize(_loadedImageSize, MaxMediaWidth, MaxMediaHeight);
                _picMedia.Size = displaySize;
                _picMedia.Location = IsMine
                    ? new Point(this.Width - displaySize.Width - sideMargin, 2)
                    : new Point(sideMargin, 2);

                ApplyRoundedRegion(_picMedia, 14);
                contentBottom = _picMedia.Bottom;
            }
            else if (MessageType == "video")
            {
                _pnlVideo.Size = new Size(VideoBoxWidth, VideoBoxHeight);
                _pnlVideo.Location = IsMine
                    ? new Point(this.Width - VideoBoxWidth - sideMargin, 2)
                    : new Point(sideMargin, 2);

                ApplyRoundedRegion(_pnlVideo, 14);
                _pnlVideo.Invalidate();
                contentBottom = _pnlVideo.Bottom;
            }
            else if (MessageType == "voice")
            {
                _pnlVoice.Size = new Size(VoiceBoxWidth, VoiceBoxHeight);
                _pnlVoice.Location = IsMine
                    ? new Point(this.Width - _pnlVoice.Width - sideMargin, 2)
                    : new Point(sideMargin, 2);

                _pnlVoice.Invalidate();
                contentBottom = _pnlVoice.Bottom;
            }
            else
            {
                Size textSize = TextRenderer.MeasureText(
                    lblText.Text,
                    lblText.Font,
                    new Size(MaxBubbleWidth - 24, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

                int bubbleW = Math.Max(40, Math.Min(MaxBubbleWidth, textSize.Width + 24));
                int bubbleH = Math.Max(34, textSize.Height + 16);

                pnlBubble.Size = new Size(bubbleW, bubbleH);
                lblText.Location = new Point(12, 8);

                pnlBubble.Location = IsMine
                    ? new Point(this.Width - bubbleW - sideMargin, 2)
                    : new Point(sideMargin, 2);

                contentBottom = pnlBubble.Bottom;
                pnlBubble.Invalidate();
            }

            int totalHeight = contentBottom + 2;

            if (lblStatus.Visible)
            {
                lblStatus.Location = new Point(
                    this.Width - lblStatus.PreferredWidth - sideMargin - 4,
                    contentBottom + 2);
                totalHeight = lblStatus.Bottom + 2;
            }

            this.Height = totalHeight;
        }

        private static Size CalculateMediaSize(Size original, int maxW, int maxH)
        {
            if (original.Width <= 0 || original.Height <= 0)
                return new Size(maxW, 180);

            double ratio = Math.Min((double)maxW / original.Width, (double)maxH / original.Height);
            ratio = Math.Min(ratio, 1.0); // Không phóng to quá kích thước gốc nếu ảnh nhỏ

            int w = Math.Max(100, (int)Math.Round(original.Width * ratio));
            int h = Math.Max(80, (int)Math.Round(original.Height * ratio));
            return new Size(w, h);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control.Width <= 0 || control.Height <= 0)
                return;

            RectangleF rect = new RectangleF(0, 0, control.Width, control.Height);
            float r = Math.Min(radius, Math.Min(rect.Width, rect.Height) / 2f);
            using (GraphicsPath path = CreateRoundedPath(rect, r))
            {
                Region oldRegion = control.Region;
                control.Region = new Region(path);
                oldRegion?.Dispose();
            }
        }

        // Vẽ nút Play ở giữa khung video (chỉ có khung và biểu tượng phát, không có chữ)
        private void PnlVideo_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            int cx = _pnlVideo.Width / 2;
            int cy = _pnlVideo.Height / 2;
            int circleRadius = 24;

            using (var circleBrush = new SolidBrush(Color.FromArgb(170, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(
                    circleBrush,
                    cx - circleRadius,
                    cy - circleRadius,
                    circleRadius * 2,
                    circleRadius * 2);
            }

            Point[] triangle =
            {
                new Point(cx - 7, cy - 11),
                new Point(cx - 7, cy + 11),
                new Point(cx + 12, cy)
            };

            using (var playBrush = new SolidBrush(Color.FromArgb(28, 28, 30)))
            {
                e.Graphics.FillPolygon(playBrush, triangle);
            }
        }

        private void pnlBubble_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            RectangleF rect = new RectangleF(0.5f, 0.5f, pnlBubble.Width - 1.5f, pnlBubble.Height - 1.5f);
            float r = Math.Min(BubbleRadius, Math.Min(rect.Width, rect.Height) / 2f);

            using (GraphicsPath path = CreateRoundedPath(rect, r))
            using (var brush = new SolidBrush(IsMine ? MyBubbleColor : OtherBubbleColor))
            {
                e.Graphics.FillPath(brush, path);
            }
        }

        private void itemRecall_Click(object sender, EventArgs e)
        {
            RecallRequested?.Invoke(this);
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Vẽ bong bóng tin nhắn thoại dạng dải sóng âm kèm nút Play/Stop và đồng hồ
        private void PnlVoice_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = IsMine ? MyBubbleColor : OtherBubbleColor;
            Color fg = IsMine ? Color.White : Color.FromArgb(38, 38, 38);
            Color idleWaveColor = IsMine ? Color.FromArgb(215, 255, 255, 255) : Color.FromArgb(110, 110, 115);
            Color dimWaveColor = IsMine ? Color.FromArgb(105, 255, 255, 255) : Color.FromArgb(185, 185, 190);

            RectangleF rect = new RectangleF(0.5f, 0.5f, _pnlVoice.Width - 1.5f, _pnlVoice.Height - 1.5f);
            float r = Math.Min(VoiceBoxHeight / 2f, Math.Min(rect.Width, rect.Height) / 2f);
            using (GraphicsPath bgPath = CreateRoundedPath(rect, r))
            using (var bgBrush = new SolidBrush(bg))
            {
                e.Graphics.FillPath(bgBrush, bgPath);
            }

            // 1. Nút tròn Play / Stop bên trái
            int cx = 23, cy = _pnlVoice.Height / 2;
            using (var circleBrush = new SolidBrush(IsMine ? Color.FromArgb(65, 255, 255, 255) : Color.FromArgb(220, 220, 225)))
            {
                e.Graphics.FillEllipse(circleBrush, cx - 13, cy - 13, 26, 26);
            }

            using (var fgBrush = new SolidBrush(fg))
            {
                if (_isPlayingVoice || _isLoadingVoice)
                {
                    e.Graphics.FillRectangle(fgBrush, cx - 4, cy - 4, 8, 8);
                }
                else
                {
                    Point[] tri = { new Point(cx - 3, cy - 6), new Point(cx - 3, cy + 6), new Point(cx + 6, cy) };
                    e.Graphics.FillPolygon(fgBrush, tri);
                }
            }

            // 2. Dải sóng âm ở giữa (phần đã phát sáng rõ, phần chưa phát dịu hơn)
            int startX = 46;
            int barW = 3;
            int gap = 3;
            int activeBars = (_isPlayingVoice && _voiceTotalMs > 0)
                ? Math.Max(1, (int)Math.Round(_voiceProgress * VoiceWavePattern.Length))
                : 0;

            for (int i = 0; i < VoiceWavePattern.Length; i++)
            {
                int h = VoiceWavePattern[i];
                int x = startX + i * (barW + gap);
                int y = cy - h / 2;

                Color barColor;
                if (_isPlayingVoice)
                    barColor = (i < activeBars) ? fg : dimWaveColor;
                else if (_isLoadingVoice)
                    barColor = dimWaveColor;
                else
                    barColor = idleWaveColor;

                RectangleF barRect = new RectangleF(x, y, barW, h);
                float barRadius = Math.Min(1.5f, Math.Min(barRect.Width, barRect.Height) / 2f);
                using (var path = CreateRoundedPath(barRect, barRadius))
                using (var barBrush = new SolidBrush(barColor))
                {
                    e.Graphics.FillPath(barBrush, path);
                }
            }

            // 3. Thời gian bên phải ("..." khi đang tải, 0:05 khi phát/đã biết thời lượng, "Thoại" lúc chưa tải)
            int showSec = _isPlayingVoice ? _voicePosSec : _voiceTotalSec;
            string timeText = _isLoadingVoice
                ? "..."
                : ((_isPlayingVoice || _voiceTotalSec > 0) ? $"{showSec / 60}:{showSec % 60:00}" : "Thoại");

            using (var textBrush = new SolidBrush(fg))
            using (var font = new Font("Segoe UI", 8.5f, FontStyle.Regular))
            using (var sf = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center })
            {
                e.Graphics.DrawString(timeText, font, textBrush, new RectangleF(164, 0, 46, _pnlVoice.Height), sf);
            }
        }

        private void StopVoicePlayback()
        {
            _voicePlayRequestId++;

            if (_currentlyPlayingBubble == this)
                _currentlyPlayingBubble = null;

            _voiceCheckTimer?.Stop();
            _voiceCheckTimer?.Dispose();
            _voiceCheckTimer = null;

            if (!string.IsNullOrEmpty(_voiceAlias))
            {
                mciSendString($"stop {_voiceAlias}", null, 0, IntPtr.Zero);
                mciSendString($"close {_voiceAlias}", null, 0, IntPtr.Zero);
                _voiceAlias = null;
            }

            if (!string.IsNullOrEmpty(_tempPlayPath) && File.Exists(_tempPlayPath))
            {
                try { File.Delete(_tempPlayPath); } catch { }
                _tempPlayPath = null;
            }

            _isLoadingVoice = false;
            _isPlayingVoice = false;
            _voiceProgress = 0;
            _voicePosSec = 0;

            if (!this.IsDisposed && _pnlVoice != null && !_pnlVoice.IsDisposed)
                _pnlVoice.Invalidate();
        }

        private async Task TogglePlayVoiceAsync()
        {
            if (_isPlayingVoice || _isLoadingVoice)
            {
                StopVoicePlayback();
                return;
            }

            if (string.IsNullOrWhiteSpace(MediaUrl))
                return;

            if (_currentlyPlayingBubble != null && _currentlyPlayingBubble != this && !_currentlyPlayingBubble.IsDisposed)
            {
                _currentlyPlayingBubble.StopVoicePlayback();
            }

            int requestId = ++_voicePlayRequestId;
            _currentlyPlayingBubble = this;
            _isLoadingVoice = true;
            _voiceProgress = 0;
            _voicePosSec = 0;
            _pnlVoice.Invalidate();

            string tempPath = null;

            try
            {
                byte[] audioBytes;
                if (File.Exists(MediaUrl))
                    audioBytes = await Task.Run(() => File.ReadAllBytes(MediaUrl));
                else
                    audioBytes = await MediaHttp.GetByteArrayAsync(MediaUrl);

                if (requestId != _voicePlayRequestId || this.IsDisposed || !this.IsHandleCreated)
                    return;

                if (audioBytes == null || audioBytes.Length == 0)
                {
                    StopVoicePlayback();
                    MessageBox.Show("File tin nhắn thoại bị rỗng hoặc lỗi.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                tempPath = Path.Combine(Path.GetTempPath(), $"play_{Guid.NewGuid():N}.wav");
                await Task.Run(() => File.WriteAllBytes(tempPath, audioBytes));

                if (requestId != _voicePlayRequestId || this.IsDisposed || !this.IsHandleCreated)
                {
                    if (File.Exists(tempPath))
                    {
                        try { File.Delete(tempPath); } catch { }
                    }
                    return;
                }

                _tempPlayPath = tempPath;
                _voiceAlias = $"voice_{Guid.NewGuid():N}";

                int openRes = mciSendString($"open \"{_tempPlayPath}\" type waveaudio alias {_voiceAlias}", null, 0, IntPtr.Zero);
                if (openRes != 0)
                {
                    StopVoicePlayback();
                    MessageBox.Show("Không thể mở file âm thanh này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                mciSendString($"set {_voiceAlias} time format milliseconds", null, 0, IntPtr.Zero);

                var lenSb = new StringBuilder(32);
                mciSendString($"status {_voiceAlias} length", lenSb, lenSb.Capacity, IntPtr.Zero);
                int.TryParse(lenSb.ToString().Trim(), out _voiceTotalMs);
                _voiceTotalSec = Math.Max(0, (int)Math.Round(_voiceTotalMs / 1000.0));

                int playRes = mciSendString($"play {_voiceAlias}", null, 0, IntPtr.Zero);
                if (playRes != 0)
                {
                    StopVoicePlayback();
                    MessageBox.Show("Không thể phát tin nhắn thoại này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                _isLoadingVoice = false;
                _isPlayingVoice = true;
                _pnlVoice.Invalidate();

                // Kiểm tra tiến độ trên UI Thread (WinForms Timer) để chạy sóng âm và tự dừng khi phát xong
                _voiceCheckTimer = new Timer { Interval = 150 };
                _voiceCheckTimer.Tick += (s, e) =>
                {
                    if (string.IsNullOrEmpty(_voiceAlias))
                    {
                        StopVoicePlayback();
                        return;
                    }

                    var modeSb = new StringBuilder(32);
                    mciSendString($"status {_voiceAlias} mode", modeSb, modeSb.Capacity, IntPtr.Zero);
                    if (!string.Equals(modeSb.ToString().Trim(), "playing", StringComparison.OrdinalIgnoreCase))
                    {
                        StopVoicePlayback();
                        return;
                    }

                    var posSb = new StringBuilder(32);
                    mciSendString($"status {_voiceAlias} position", posSb, posSb.Capacity, IntPtr.Zero);
                    if (int.TryParse(posSb.ToString().Trim(), out int posMs) && _voiceTotalMs > 0)
                    {
                        _voicePosSec = Math.Max(0, posMs / 1000);
                        _voiceProgress = Math.Min(1.0, (double)posMs / _voiceTotalMs);
                        _pnlVoice.Invalidate();
                    }
                };
                _voiceCheckTimer.Start();
            }
            catch
            {
                if (tempPath != null && _tempPlayPath != tempPath && File.Exists(tempPath))
                {
                    try { File.Delete(tempPath); } catch { }
                }

                if (requestId == _voicePlayRequestId)
                {
                    StopVoicePlayback();
                    MessageBox.Show("Không thể phát tin nhắn thoại này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
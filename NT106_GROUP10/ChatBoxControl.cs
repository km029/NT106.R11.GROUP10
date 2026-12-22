using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.Collections.Generic; 
using System.Linq;                
using System.Threading.Tasks;     

namespace NT106_GROUP10
{
    public partial class ChatBoxControl : UserControl
    {
        private const int MIN_TEXT_HEIGHT = 24;   // Cao 1 dòng chữ
        private const int MAX_TEXT_HEIGHT = 110;  // Cao tối đa ~5 dòng rồi hiện thanh cuộn
        private const int INPUT_PADDING_V = 26;   // 50 - 24 = 26px đệm trong pnlInputBox
        private const int BOTTOM_PADDING_V = 35;  // 85 - 50 = 35px đệm trong pnlChatBottom
        private readonly Color _themeBlue = Color.FromArgb(0, 149, 246 );

        private string _currentPartnerId; // Lưu user_id của người đang chat cùng
        private readonly List<MessageBubbleControl> _bubbles = new List<MessageBubbleControl>(); // Danh sách bong bóng đang hiển thị
        private bool _isSending; // Chống bấm gửi liên tục 2 lần gây trùng tin

        public string CurrentPartnerId => _currentPartnerId; // Cho phép MessengerControl đọc xem đang mở chat với ai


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
            TcpChatClient.OnPacketReceived += HandleIncomingPacket; // Lắng nghe gói tin real-time (CHAT_MSG, SEEN, RECALL) từ TCP Server
            this.Disposed += (s, e) => TcpChatClient.OnPacketReceived -= HandleIncomingPacket; // Hủy đăng ký sự kiện khi đóng control để tránh rò rỉ bộ nhớ / lỗi gọi lại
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
            btnSend.Image = TintImage(btnSend.Image, _themeBlue);
            this.BackColor = Color.White;
            flpMessages.BackColor = Color.White;

            //  Bo tròn avatar và vẽ khung nhập viên thuốc có viền mảnh
            MakeCircular(picAvartar);
            pnlInputBox.BackColor = Color.White;
            txtMessage.BackColor = Color.White;

            MessengerControl.ApplyRoundedRegion(pnlInputBox, 25);
            pnlInputBox.Resize += (s, e) =>
            {
                int r = Math.Min(25, pnlInputBox.Height / 2);
                MessengerControl.ApplyRoundedRegion(pnlInputBox, r);
                pnlInputBox.Invalidate(); // Xóa viền cũ và vẽ lại viền mới ngay khi đổi chiều cao
            };
            pnlInputBox.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                Color borderColor = txtMessage.Focused ? _themeBlue : Color.FromArgb(219, 219, 219);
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


   
            txtMessage.Multiline = true;
            txtMessage.WordWrap = true;
            txtMessage.ScrollBars = ScrollBars.None;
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

            // Sự kiện gửi tin nhắn (Enter để gửi, Shift + Enter để xuống dòng)
            btnSend.Click += async (s, e) => await TriggerSendTextAsync();
            txtMessage.KeyDown += async (s, e) =>
            {
                if (e.KeyCode == Keys.Enter && !e.Shift)
                {
                    e.SuppressKeyPress = true;
                    await TriggerSendTextAsync();
                }
            };

            // Gắn sự kiện cho các nút chức năng
            btnImage.Click += (s, e) => OnImageClicked?.Invoke();
            btnFile.Click += (s, e) => OnFileClicked?.Invoke();
            btnVoice.Click += (s, e) => OnVoiceClicked?.Invoke();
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
                    AddBubbleControl(msg.Id, msg.Content, isMine, msg.IsSeen, msg.CreatedAt);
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
            if (_isSending) return;

            string msg = txtMessage.Text.Trim();
            if (string.IsNullOrWhiteSpace(msg) || msg == "Tin nhắn...")
                return;

            if (string.IsNullOrWhiteSpace(_currentPartnerId))
            {
                OnSendTextClicked?.Invoke(msg);
                return;
            }

            _isSending = true;
            try
            {
                txtMessage.Clear();
                txtMessage.Focus();
                AdjustInputHeight();

                ChatMessageItem saved = await SupabaseChatService.SendMessageAsync(_currentPartnerId, msg);
                if (saved == null) return;

                AddBubbleControl(saved.Id, saved.Content, true, false, saved.CreatedAt);
                RefreshStatusLabels();
                ScrollToBottom();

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
            catch (Exception ex)
            {
                MessageBox.Show("Gửi tin nhắn thất bại: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSending = false;
            }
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
                    AddBubbleControl(packet.MessageId, packet.Content, false, false, createdAt);
                    RefreshStatusLabels();
                    ScrollToBottom();

                    _ = MarkSeenAndNotifyAsync(packet.SenderId);
                    break;

                case "SEEN":
                    foreach (var bubble in _bubbles.Where(b => b.IsMine))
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

            try
            {
                bool deleted = await SupabaseChatService.DeleteMessageAsync(bubble.MessageId);
                if (!deleted)
                {
                    MessageBox.Show("Không thể thu hồi tin nhắn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string messageId = bubble.MessageId;
                RemoveBubbleControl(bubble);
                RefreshStatusLabels();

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

        private MessageBubbleControl AddBubbleControl(string messageId, string content, bool isMine, bool isSeen, DateTime createdAt)
        {
            var bubble = new MessageBubbleControl();
            bubble.BindData(messageId, content, isMine, isSeen, createdAt, GetBubbleContainerWidth(), false);
            bubble.RecallRequested += HandleRecallRequested;

            _bubbles.Add(bubble);
            flpMessages.Controls.Add(bubble);
            return bubble;
        }

        private void RemoveBubbleControl(MessageBubbleControl bubble)
        {
            bubble.RecallRequested -= HandleRecallRequested;
            _bubbles.Remove(bubble);
            flpMessages.Controls.Remove(bubble);
            bubble.Dispose();
        }

        private void ClearMessages()
        {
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
            MessageBubbleControl lastMine = _bubbles.LastOrDefault(b => b.IsMine);
            foreach (var bubble in _bubbles)
            {
                bool showStatus = bubble.IsMine && bubble == lastMine;
                bubble.UpdateStatus(showStatus, bubble.IsSeen);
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
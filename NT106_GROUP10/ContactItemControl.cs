using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ContactItemControl : UserControl
    {
        private UserSearchResult _friend;
        private bool _isSelected = false;
        private bool _isUnread = false;

        private readonly Color _normalColor = Color.White;
        private readonly Color _hoverColor = Color.FromArgb(243, 244, 246);
        private readonly Color _selectedColor = Color.FromArgb(235, 238, 242);

        internal event Action<UserSearchResult> ItemClicked;
        public Image AvatarImage => picAvatar.Image;
        public string FriendUserId => _friend?.Id;

        public ContactItemControl()
        {
            InitializeComponent();
            SetupEvents();
        }

        private void SetupEvents()
        {
            this.DoubleBuffered = true;

            // Bo góc thẻ
            MessengerControl.ApplyRoundedRegion(this, 12);
            this.Resize += (s, e) => MessengerControl.ApplyRoundedRegion(this, 12);

            Control[] all = { this, picAvatar, lblDisplayName, lblStatus, lblLastMessage };
            foreach (var c in all)
            {
                c.Cursor = Cursors.Hand;
                c.Click += (s, e) =>
                {
                    if (_friend != null) ItemClicked?.Invoke(_friend);
                };
                c.MouseEnter += (s, e) =>
                {
                    if (!_isSelected) ApplyBackgroundColor(_hoverColor);
                };
                c.MouseLeave += (s, e) =>
                {
                    if (!_isSelected && !this.ClientRectangle.Contains(this.PointToClient(Cursor.Position)))
                        ApplyBackgroundColor(_normalColor);
                };
            }
        }

        private void ApplyBackgroundColor(Color color)
        {
            this.SuspendLayout();
            this.BackColor = color;
            picAvatar.BackColor = color;
            lblDisplayName.BackColor = color;
            lblStatus.BackColor = color;
            lblLastMessage.BackColor = color;
            this.ResumeLayout(false);
        }

        private void RepositionStatusLabel()
        {
            lblStatus.Location = new Point(
                lblDisplayName.Right + 2,
                lblDisplayName.Top + (lblDisplayName.Height - lblStatus.Height) / 2
            );
        }

        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            ApplyBackgroundColor(selected ? _selectedColor : _normalColor);
        }

        /// Bật/tắt trạng thái in đậm và màu chữ đậm khi có tin nhắn chưa đọc
        public void SetUnread(bool unread)
        {
            _isUnread = unread;
            lblLastMessage.Font = new Font(
                lblLastMessage.Font,
                unread ? FontStyle.Bold : FontStyle.Regular
            );
            lblLastMessage.ForeColor = unread
                ? Color.FromArgb(20, 20, 20)
                : Color.Gray;
        }
        public void SetLastMessage(string previewText, string timeAgo = null)
        {
            if (string.IsNullOrWhiteSpace(previewText))
            {
                lblLastMessage.Text = "Chưa có tin nhắn";
                return;
            }
            lblLastMessage.Text = string.IsNullOrWhiteSpace(timeAgo)
                ? previewText
                : $"{previewText} · {timeAgo}";
        }

        private Image MakeCircularImage(Image src, int size)
        {
            Bitmap dst = new Bitmap(size, size);
            using (Graphics g = Graphics.FromImage(dst))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(0, 0, size - 1, size - 1);
                    g.SetClip(path);
                    g.DrawImage(src, 0, 0, size, size);
                }
            }
            return dst;
        }

        internal async Task BindAsync(UserSearchResult friend, string lastMessage = null, string timeAgo = null)
        {
            _friend = friend;

            lblDisplayName.Text = string.IsNullOrWhiteSpace(friend.DisplayName)
                ? friend.Username
                : friend.DisplayName;

            bool isOnline = string.Equals(friend.Status, "online", StringComparison.OrdinalIgnoreCase);
            lblStatus.Text = "●";
            lblStatus.ForeColor = isOnline
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(156, 163, 175);
            RepositionStatusLabel();

            SetLastMessage(lastMessage, timeAgo);

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(friend.AvatarUrl);
            if (avatar != null && !IsDisposed)
            {
                Image oldAvatar = picAvatar.Image;
                picAvatar.Image = MakeCircularImage(avatar, 48);
                oldAvatar?.Dispose();
            }
        }
    }
}
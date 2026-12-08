using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ConversationItemControl : UserControl
    {
        private UserSearchResult _friend;
        private bool _selected;
        private bool _hovered;

        internal UserSearchResult Friend { get { return _friend; } }
        internal event Action<UserSearchResult> ConversationClicked;

        public ConversationItemControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Hand;

            if (picAvatar != null)
            {
                UiHelper.StyleCircularAvatar(picAvatar);
                picAvatar.SizeChanged += (s, e) => UiHelper.StyleCircularAvatar(picAvatar);
            }

            WireClick(this);
            WireClick(picAvatar);
            WireClick(lblName);
            WireClick(lblPreview);
            WireClick(lblTime);
            WireClick(pnlUnreadDot);

            this.MouseEnter += (s, e) => { _hovered = true; ApplyState(); };
            this.MouseLeave += (s, e) =>
            {
                if (!this.ClientRectangle.Contains(this.PointToClient(Cursor.Position)))
                {
                    _hovered = false;
                    ApplyState();
                }
            };
        }

        private void WireClick(Control c)
        {
            if (c == null) return;
            c.Cursor = Cursors.Hand;
            c.Click += (s, e) =>
            {
                if (_friend != null) ConversationClicked?.Invoke(_friend);
            };
            c.MouseEnter += (s, e) => { _hovered = true; ApplyState(); };
        }

        internal async Task BindAsync(UserSearchResult friend, ConversationSummary summary)
        {
            _friend = friend ?? new UserSearchResult();
            lblName.Text = !string.IsNullOrWhiteSpace(_friend.DisplayName)
                ? _friend.DisplayName
                : (_friend.Username ?? "Người dùng");

            string preview = "Bắt đầu cuộc trò chuyện";
            string time = "";
            bool unread = false;

            if (summary != null)
            {
                unread = summary.UnreadCount > 0;
                string content = (summary.LastMessage ?? "").Replace("\r", " ").Replace("\n", " ").Trim();
                if (content.Length > 34) content = content.Substring(0, 34) + "...";
                preview = (summary.LastMessageIsMine ? "Bạn: " : "") + content;
                time = FormatTime(summary.LastMessageAt);
            }

            lblPreview.Text = preview;
            lblTime.Text = time;
            lblTime.Visible = !string.IsNullOrEmpty(time);

            pnlUnreadDot.Visible = unread;
            lblPreview.Font = new Font("Segoe UI", 9F, unread ? FontStyle.Bold : FontStyle.Regular);
            lblPreview.ForeColor = unread ? ColorTranslator.FromHtml("#050505") : ColorTranslator.FromHtml("#65676B");
            lblTime.ForeColor = unread ? ColorTranslator.FromHtml("#0866FF") : ColorTranslator.FromHtml("#65676B");
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            ApplyState();

            picAvatar.Image = null;
            UiHelper.StyleCircularAvatar(picAvatar);

            if (!string.IsNullOrWhiteSpace(_friend.AvatarUrl))
            {
                try
                {
                    var img = await SupabaseHomeService.LoadImageFromUrlAsync(_friend.AvatarUrl);
                    if (img != null && !IsDisposed)
                    {
                        picAvatar.Image = img;
                        UiHelper.StyleCircularAvatar(picAvatar);
                    }
                }
                catch { }
            }
        }

        internal void SetSelected(bool selected)
        {
            _selected = selected;
            ApplyState();
        }

        private void ApplyState()
        {
            Color baseColor = _selected ? ColorTranslator.FromHtml("#EBF5FF") : Color.White;
            Color hoverColor = _selected ? ColorTranslator.FromHtml("#DFEFFF") : ColorTranslator.FromHtml("#F2F2F2");
            this.BackColor = _hovered ? hoverColor : baseColor;
            pnlUnreadDot.BackColor = ColorTranslator.FromHtml("#0866FF");
        }

        private static string FormatTime(DateTime dt)
        {
            if (dt == DateTime.MinValue) return "";
            DateTime local = dt.Kind == DateTimeKind.Utc ? dt.ToLocalTime() : dt;
            DateTime now = DateTime.Now;
            if (local.Date == now.Date) return local.ToString("HH:mm");
            if ((now.Date - local.Date).TotalDays < 7) return local.ToString("ddd HH:mm");
            return local.ToString("dd/MM");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        }
    }
}
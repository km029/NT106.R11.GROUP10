using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Một dòng trong danh sách đoạn chat: avatar, tên, tin nhắn cuối, giờ và nút "⋯" khi hover.
    public partial class ConversationItemControl : UserControl
    {
        private UserSearchResult _friend;
        private bool _selected;
        private bool _hovered;
        private bool _menuOpen;
        private bool _archived;
        private bool _unread;
        private string _timeText = "";

        internal UserSearchResult Friend { get { return _friend; } }
        internal bool Archived { get { return _archived; } }

        internal event Action<UserSearchResult> ConversationClicked;
        internal event Action<UserSearchResult> ArchiveRequested;
        internal event Action<UserSearchResult> DeleteRequested;
        internal event Action<UserSearchResult> CallRequested;
        internal event Action<UserSearchResult> VideoRequested;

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

            WireHover(this);
            WireHover(picAvatar);
            WireHover(lblName);
            WireHover(lblPreview);
            WireHover(pnlUnreadDot);

            if (btnMore != null)
            {
                btnMore.MouseEnter += (s, e) => SetHovered(true);
                btnMore.MouseLeave += (s, e) => EvaluateHoverFromCursor();
                btnMore.Resize += (s, e) => ApplyRoundedRegion(btnMore, 16);
                ApplyRoundedRegion(btnMore, 16);
            }
        }

        private void WireClick(Control c)
        {
            if (c == null) return;
            c.Cursor = Cursors.Hand;
            c.Click += (s, e) =>
            {
                if (_friend != null) ConversationClicked?.Invoke(_friend);
            };
        }

        private void WireHover(Control c)
        {
            if (c == null) return;
            c.MouseEnter += (s, e) => SetHovered(true);
            c.MouseLeave += (s, e) => EvaluateHoverFromCursor();
        }

        private void EvaluateHoverFromCursor()
        {
            if (_menuOpen) return;
            bool inside = this.ClientRectangle.Contains(this.PointToClient(Cursor.Position));
            SetHovered(inside);
        }

        private void SetHovered(bool hovered)
        {
            bool changed = _hovered != hovered;
            _hovered = hovered;
            if (changed) ApplyHoverVisuals();
        }

        private void ApplyHoverVisuals()
        {
            bool showMore = _hovered || _menuOpen;
            if (btnMore != null)
            {
                btnMore.Visible = showMore;
                if (showMore) btnMore.BringToFront();
            }
            if (lblTime != null)
                lblTime.Visible = !showMore && !string.IsNullOrEmpty(_timeText);
            if (pnlUnreadDot != null)
                pnlUnreadDot.Visible = _unread && !showMore;

            ApplyState();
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

            _unread = unread;
            _timeText = time;

            lblPreview.Text = preview;
            lblTime.Text = time;
            lblPreview.Font = new Font("Segoe UI", 9F, unread ? FontStyle.Bold : FontStyle.Regular);
            lblPreview.ForeColor = unread ? ColorTranslator.FromHtml("#050505") : ColorTranslator.FromHtml("#65676B");
            lblTime.ForeColor = unread ? ColorTranslator.FromHtml("#0866FF") : ColorTranslator.FromHtml("#65676B");
            lblName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            ApplyHoverVisuals();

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

        internal void SetArchived(bool archived)
        {
            _archived = archived;
        }

        private void ApplyState()
        {
            Color baseColor = _selected ? ColorTranslator.FromHtml("#EBF5FF") : Color.White;
            Color hoverColor = _selected ? ColorTranslator.FromHtml("#DFEFFF") : ColorTranslator.FromHtml("#F2F2F2");
            this.BackColor = _hovered ? hoverColor : baseColor;
            pnlUnreadDot.BackColor = ColorTranslator.FromHtml("#0866FF");
        }

        private void btnMore_Click(object sender, EventArgs e)
        {
            if (_friend == null) return;

            _menuOpen = true;
            mnuArchiveItem.Text = _archived ? "Bỏ lưu trữ" : "Lưu trữ";
            ApplyHoverVisuals();

            cmsItem.Show(btnMore, new Point(btnMore.Width - cmsItem.Width, btnMore.Height + 4));
        }

        private void cmsItem_Closed(object sender, ToolStripDropDownClosedEventArgs e)
        {
            _menuOpen = false;
            EvaluateHoverFromCursor();
        }

        private void mnuCall_Click(object sender, EventArgs e)
        {
            CallRequested?.Invoke(_friend);
        }

        private void mnuVideo_Click(object sender, EventArgs e)
        {
            VideoRequested?.Invoke(_friend);
        }

        private void mnuArchiveItem_Click(object sender, EventArgs e)
        {
            ArchiveRequested?.Invoke(_friend);
        }

        private void mnuDeleteItem_Click(object sender, EventArgs e)
        {
            DeleteRequested?.Invoke(_friend);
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

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width <= 0 || control.Height <= 0) return;
            try
            {
                int d = radius * 2;
                using (var path = new GraphicsPath())
                {
                    Rectangle r = new Rectangle(0, 0, control.Width, control.Height);
                    path.AddArc(r.X, r.Y, d, d, 180, 90);
                    path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                    path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                    path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                    path.CloseFigure();
                    control.Region = new Region(path);
                }
            }
            catch { }
        }
    }
}

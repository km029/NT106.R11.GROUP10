using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class LikedReelItemCard : UserControl
    {
        private static Image _thumbPlaceholder;
        private readonly ToolTip _tip = new ToolTip();

        public event EventHandler UnlikeRequested;
        public event EventHandler OpenRequested;

        public ReelItem Item { get; private set; }

        public LikedReelItemCard()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BorderStyle = BorderStyle.None;
            this.Cursor = Cursors.Hand;

            UiHelper.StyleCard(this, radius: 12, borderHex: "#E5EAF3");
            UiHelper.StyleCard(btnUnlike, radius: 18, borderHex: "#F2C7D0");
            UiHelper.AddHoverEffect(this, Color.White, Color.FromArgb(247, 249, 252));

            btnUnlike.Font = new Font("Segoe UI Symbol", 13F, FontStyle.Regular);
            btnUnlike.TextAlign = ContentAlignment.MiddleCenter;

            picThumb.Image = GetPlaceholderThumb();
            picThumb.Cursor = Cursors.Hand;

            btnUnlike.Click += (s, e) => UnlikeRequested?.Invoke(this, EventArgs.Empty);

            this.Click += (s, e) => OpenRequested?.Invoke(this, EventArgs.Empty);
            picThumb.Click += (s, e) => OpenRequested?.Invoke(this, EventArgs.Empty);
            lblAuthor.Click += (s, e) => OpenRequested?.Invoke(this, EventArgs.Empty);
            lblCaption.Click += (s, e) => OpenRequested?.Invoke(this, EventArgs.Empty);

            this.Disposed += (s, e) => _tip.Dispose();
        }

        public LikedReelItemCard(ReelItem item) : this()
        {
            Item = item;
            Bind(item);
        }

        private void Bind(ReelItem item)
        {
            if (item == null) return;

            lblAuthor.Text = "@" + (string.IsNullOrWhiteSpace(item.AuthorUsername) ? "nguoidung" : item.AuthorUsername);
            lblCaption.Text = string.IsNullOrWhiteSpace(item.Caption) ? " " : item.Caption;

            btnUnlike.Text = "♥";
            btnUnlike.ForeColor = Color.FromArgb(239, 68, 68);
            btnUnlike.BackColor = Color.FromArgb(255, 241, 242);

            string tooltip = $"@{item.AuthorUsername}\n{item.Caption}\n{item.LikeCount} lượt tim";
            _tip.SetToolTip(this, tooltip);
            _tip.SetToolTip(picThumb, tooltip);
            _tip.SetToolTip(lblCaption, tooltip);
        }

        public void SetBusy(bool busy)
        {
            if (IsDisposed) return;
            btnUnlike.Enabled = !busy;
            btnUnlike.Text = busy ? "..." : "♥";
            btnUnlike.Cursor = busy ? Cursors.WaitCursor : Cursors.Hand;
        }

        private static Image GetPlaceholderThumb()
        {
            if (_thumbPlaceholder != null) return _thumbPlaceholder;

            var bmp = new Bitmap(196, 175);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;

                using (var bg = new LinearGradientBrush(
                    new Rectangle(0, 0, bmp.Width, bmp.Height),
                    Color.FromArgb(43, 50, 64),
                    Color.FromArgb(15, 17, 21),
                    LinearGradientMode.Vertical))
                {
                    g.FillRectangle(bg, 0, 0, bmp.Width, bmp.Height);
                }

                // Vòng tròn trắng mờ + tam giác play ở giữa
                int cx = bmp.Width / 2;
                int cy = bmp.Height / 2;
                using (var circle = new SolidBrush(Color.FromArgb(210, 255, 255, 255)))
                {
                    g.FillEllipse(circle, cx - 24, cy - 24, 48, 48);
                }

                using (var play = new SolidBrush(Color.FromArgb(32, 36, 44)))
                using (var path = new GraphicsPath())
                {
                    path.AddPolygon(new[]
                    {
                        new Point(cx - 7, cy - 12),
                        new Point(cx - 7, cy + 12),
                        new Point(cx + 13, cy)
                    });
                    g.FillPath(play, path);
                }

                using (var font = new Font("Segoe UI", 8F, FontStyle.Bold))
                using (var textBrush = new SolidBrush(Color.FromArgb(220, 255, 255, 255)))
                {
                    g.DrawString("REELS", font, textBrush, 10, 10);
                }
            }

            _thumbPlaceholder = bmp;
            return _thumbPlaceholder;
        }
    }
}
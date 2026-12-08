using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public static class UiHelper
    {
        private sealed class AvatarStyleState
        {
            public bool HasStoryRing;
            public bool ShowOnlineDot;
            public Color RingColor;
        }

        private sealed class CardStyleState
        {
            public int Radius;
            public Color BorderColor;
            public Color FillNormal;
            public Color FillHover;
            public bool IsHovered;
        }

        public static void StyleCard(Control ctrl, int radius = 12, string borderHex = "#CED0D4")
        {
            if (ctrl == null) return;
            Color borderColor = ColorTranslator.FromHtml(borderHex);

            if (ctrl is Button btn)
            {
                Color fillNormal = btn.BackColor;
                Color fillHover = btn.FlatAppearance.MouseOverBackColor.IsEmpty
                    ? ControlPaint.Light(fillNormal, 0.15f)
                    : btn.FlatAppearance.MouseOverBackColor;

                var state = btn.Tag as CardStyleState;
                bool isFirstBind = state == null;
                if (state == null)
                {
                    state = new CardStyleState();
                    btn.Tag = state;
                }

                state.Radius = radius;
                state.BorderColor = borderColor;
                state.FillNormal = fillNormal;
                state.FillHover = fillHover;

                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;

                if (isFirstBind)
                {
                    btn.MouseEnter += (s, e) =>
                    {
                        if (btn.Tag is CardStyleState st)
                        {
                            st.IsHovered = true;
                            btn.Invalidate();
                        }
                    };
                    btn.MouseLeave += (s, e) =>
                    {
                        if (btn.Tag is CardStyleState st)
                        {
                            st.IsHovered = false;
                            btn.Invalidate();
                        }
                    };
                    btn.Paint += (s, e) =>
                    {
                        if (btn.Width <= 2 || btn.Height <= 2) return;
                        if (!(btn.Tag is CardStyleState st)) return;

                        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
                        e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                        Color parentBg = btn.Parent?.BackColor ?? ColorTranslator.FromHtml("#1A1A1A");
                        e.Graphics.Clear(parentBg);

                        RectangleF rect = new RectangleF(0.5f, 0.5f, btn.Width - 2f, btn.Height - 2f);
                        float r = Math.Min(st.Radius, Math.Min(rect.Width, rect.Height) / 2f);

                        using (GraphicsPath path = CreateRoundedPath(rect, r))
                        using (var fillBrush = new SolidBrush(st.IsHovered ? st.FillHover : st.FillNormal))
                        using (var borderPen = new Pen(st.BorderColor, 1f))
                        {
                            e.Graphics.FillPath(fillBrush, path);
                            e.Graphics.DrawPath(borderPen, path);
                        }

                        TextRenderer.DrawText(
                            e.Graphics,
                            btn.Text,
                            btn.Font,
                            new Rectangle(0, 0, btn.Width, btn.Height),
                            btn.ForeColor,
                            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding
                        );
                    };
                }

                btn.Invalidate();
                return;
            }

            var panelState = ctrl.Tag as CardStyleState;
            bool isFirstPanelBind = panelState == null;
            if (panelState == null)
            {
                panelState = new CardStyleState();
                ctrl.Tag = panelState;
            }

            panelState.Radius = radius;
            panelState.BorderColor = borderColor;

            void ApplyMask()
            {
                if (ctrl.Width <= 2 || ctrl.Height <= 2) return;
                if (!(ctrl.Tag is CardStyleState st)) return;
                using (GraphicsPath path = CreateRoundedPath(new RectangleF(0, 0, ctrl.Width, ctrl.Height), st.Radius))
                {
                    ctrl.Region = new Region(path);
                }
            }

            ApplyMask();

            if (isFirstPanelBind)
            {
                ctrl.Resize += (s, e) =>
                {
                    ApplyMask();
                    ctrl.Invalidate();
                };
                ctrl.Paint += (s, e) =>
                {
                    if (ctrl.Width <= 2 || ctrl.Height <= 2) return;
                    if (!(ctrl.Tag is CardStyleState st)) return;

                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    Color parentBg = ctrl.Parent?.BackColor ?? ColorTranslator.FromHtml("#F0F2F5");
                    using (var bgPen = new Pen(parentBg, 2f))
                    using (var borderPen = new Pen(st.BorderColor, 1.2f))
                    using (GraphicsPath outerPath = CreateRoundedPath(new RectangleF(0, 0, ctrl.Width - 1f, ctrl.Height - 1f), st.Radius))
                    using (GraphicsPath innerPath = CreateRoundedPath(new RectangleF(0.6f, 0.6f, ctrl.Width - 2.2f, ctrl.Height - 2.2f), st.Radius))
                    {
                        e.Graphics.DrawPath(bgPen, outerPath);
                        e.Graphics.DrawPath(borderPen, innerPath);
                    }
                };
            }

            ctrl.Invalidate();
        }

        public static void StyleCircularAvatar(PictureBox pic, bool hasStoryRing = false, bool showOnlineDot = false, string ringHex = "#E4E6EB")
        {
            if (pic == null) return;
            Color defaultRingColor = ColorTranslator.FromHtml(ringHex);

            var state = pic.Tag as AvatarStyleState;
            bool isFirstBind = state == null;
            if (state == null)
            {
                state = new AvatarStyleState();
                pic.Tag = state;
            }

            state.HasStoryRing = hasStoryRing;
            state.ShowOnlineDot = showOnlineDot;
            state.RingColor = defaultRingColor;

            pic.Region = null;
            pic.BorderStyle = BorderStyle.None;

            if (isFirstBind)
            {
                pic.Resize += (s, e) => pic.Invalidate();
                pic.Paint += (s, e) =>
                {
                    if (pic.Width <= 2 || pic.Height <= 2) return;
                    if (!(pic.Tag is AvatarStyleState st)) return;

                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

                    Color parentBg = pic.Parent?.BackColor ?? Color.White;
                    e.Graphics.Clear(parentBg);

                    float pad = st.HasStoryRing ? 3.8f : 1.0f;
                    RectangleF imgRect = new RectangleF(pad, pad, pic.Width - pad * 2f - 1f, pic.Height - pad * 2f - 1f);

                    if (pic.Image != null && imgRect.Width > 2 && imgRect.Height > 2)
                    {
                        using (var clipPath = new GraphicsPath())
                        {
                            clipPath.AddEllipse(imgRect);
                            e.Graphics.SetClip(clipPath);
                            e.Graphics.DrawImage(pic.Image, imgRect);
                            e.Graphics.ResetClip();
                        }
                    }

                    if (st.HasStoryRing)
                    {
                        RectangleF ringRect = new RectangleF(1.2f, 1.2f, pic.Width - 3.4f, pic.Height - 3.4f);
                        using (var gradBrush = new LinearGradientBrush(
                            ringRect,
                            ColorTranslator.FromHtml("#0866FF"),
                            ColorTranslator.FromHtml("#E1306C"),
                            45f))
                        using (var ringPen = new Pen(gradBrush, 2.2f))
                        {
                            e.Graphics.DrawEllipse(ringPen, ringRect);
                        }
                    }
                    else
                    {
                        using (var pen = new Pen(st.RingColor, 1.1f))
                        {
                            e.Graphics.DrawEllipse(pen, imgRect);
                        }
                    }

                    if (st.ShowOnlineDot)
                    {
                        float dotSize = Math.Max(9f, pic.Width * 0.26f);
                        float dotX = pic.Width - dotSize - 1.5f;
                        float dotY = pic.Height - dotSize - 1.5f;
                        using (var borderBrush = new SolidBrush(parentBg))
                        using (var dotBrush = new SolidBrush(Color.FromArgb(34, 197, 94)))
                        {
                            e.Graphics.FillEllipse(borderBrush, dotX - 1.5f, dotY - 1.5f, dotSize + 3f, dotSize + 3f);
                            e.Graphics.FillEllipse(dotBrush, dotX, dotY, dotSize, dotSize);
                        }
                    }
                };
            }

            pic.Invalidate();
        }

        public static void AddHoverEffect(Control ctrl, Color normalBg, Color hoverBg)
        {
            if (ctrl == null) return;
            ctrl.BackColor = normalBg;
            ctrl.MouseEnter += (s, e) => ctrl.BackColor = hoverBg;
            ctrl.MouseLeave += (s, e) => ctrl.BackColor = normalBg;
        }

        private static GraphicsPath CreateRoundedPath(RectangleF rect, float radius)
        {
            float d = radius * 2f;
            var path = new GraphicsPath();
            if (d <= 0)
            {
                path.AddRectangle(rect);
                return path;
            }
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
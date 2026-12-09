using System;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Dòng phân cách ngày trong khung chat ("Hôm nay", "08/12/2026"...).
    public partial class MessageDateSeparatorControl : UserControl
    {
        public MessageDateSeparatorControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.Resize += (s, e) => CenterLabel();
        }

        internal void Bind(DateTime local)
        {
            lblDate.Text = local.Date == DateTime.Now.Date
                ? "Hôm nay"
                : local.ToString("dd/MM/yyyy HH:mm");
            CenterLabel();
        }

        private void CenterLabel()
        {
            lblDate.Left = Math.Max(0, (this.ClientSize.Width - lblDate.Width) / 2);
            lblDate.Top = Math.Max(0, (this.ClientSize.Height - lblDate.Height) / 2);
        }
    }
}

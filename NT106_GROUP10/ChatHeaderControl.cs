using System;
using System.Drawing;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    // Header khung chat: avatar + tên + trạng thái + nút menu.
    public partial class ChatHeaderControl : UserControl
    {
        internal event EventHandler MenuClicked;

        public ChatHeaderControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            UiHelper.StyleCircularAvatar(picAvatar);
        }

        internal void SetChat(string name, string sub, Image avatar)
        {
            lblName.Text = string.IsNullOrWhiteSpace(name) ? "Người dùng" : name;
            lblSub.Text = sub ?? "";
            picAvatar.Image = avatar;
            UiHelper.StyleCircularAvatar(picAvatar);
            btnMenu.Enabled = true;
        }

        internal void SetNoChat()
        {
            lblName.Text = "Chưa chọn chat";
            lblSub.Text = "Chọn một người để bắt đầu";
            picAvatar.Image = null;
            btnMenu.Enabled = false;
        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            MenuClicked?.Invoke(this, EventArgs.Empty);
        }

        internal Button MenuButton { get { return btnMenu; } }
    }
}

using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class FriendItemControl : UserControl
    {
        private UserSearchResult _friend;
        public string FriendUserId { get; private set; }

        // Phát sinh khi bấm vào bạn bè ở danh sách Trang chủ.
        internal event Action<UserSearchResult> FriendClicked;

        public FriendItemControl()
        {
            InitializeComponent();
            this.Size = new Size(245, 54);
            this.DoubleBuffered = true;

            Color normal = ColorTranslator.FromHtml("#F0F2F5");
            Color hover = ColorTranslator.FromHtml("#E4E6EB");
            this.BackColor = normal;
            UiHelper.AddHoverEffect(this, normal, hover);

            EventHandler openProfile = (s, e) =>
            {
                if (_friend != null)
                    FriendClicked?.Invoke(_friend);
            };
            this.Cursor = Cursors.Hand;
            this.Click += openProfile;
            picAvatar.Cursor = Cursors.Hand;
            picAvatar.Click += openProfile;
            lblDisplayName.Cursor = Cursors.Hand;
            lblDisplayName.Click += openProfile;
            lblStatus.Cursor = Cursors.Hand;
            lblStatus.Click += openProfile;
        }

        internal async Task BindAsync(UserSearchResult friend)
        {
            _friend = friend;
            FriendUserId = friend.Id;
            lblDisplayName.Text = string.IsNullOrWhiteSpace(friend.DisplayName) ? friend.Username : friend.DisplayName;

            bool isOnline = string.Equals(friend.Status, "online", StringComparison.OrdinalIgnoreCase);
            lblStatus.Text = isOnline ? "● Đang hoạt động" : "● Ngoại tuyến";
            lblStatus.ForeColor = isOnline
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(156, 163, 175);

            UiHelper.StyleCircularAvatar(picAvatar, hasStoryRing: false, showOnlineDot: isOnline);

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(friend.AvatarUrl);
            if (avatar != null && !IsDisposed)
            {
                picAvatar.Image = avatar;
            }
        }
    }
}
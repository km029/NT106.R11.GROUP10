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

        // Phát sinh khi bấm vào thẻ bạn bè ở cột bên phải Trang chủ để mở trang cá nhân của họ
        internal event Action<UserSearchResult> FriendClicked;

        public FriendItemControl()
        {
            InitializeComponent();
            this.Size = new Size(245, 54);
            this.DoubleBuffered = true;

            // Hiệu ứng đổi màu nền khi di chuột qua thẻ bạn bè
            Color normal = ColorTranslator.FromHtml("#F0F2F5");
            Color hover = ColorTranslator.FromHtml("#E4E6EB");
            this.BackColor = normal;
            UiHelper.AddHoverEffect(this, normal, hover);

            // Gắn sự kiện click cho toàn bộ thẻ và các label/avatar bên trong để mở trang cá nhân bạn bè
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

        // Gán tên, trạng thái hoạt động (online/offline), vẽ chấm xanh trên avatar và tải ảnh đại diện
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

            // Cắt tròn avatar và vẽ thêm chấm xanh lá góc dưới nếu người bạn đang online
            UiHelper.StyleCircularAvatar(picAvatar, hasStoryRing: false, showOnlineDot: isOnline);

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(friend.AvatarUrl);
            if (avatar != null && !IsDisposed)
            {
                picAvatar.Image = avatar;
            }
        }
    }
}
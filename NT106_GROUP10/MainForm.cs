using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class MainForm : Form
    {
        private ProfileControl _profileControl;
        private SearchControl _search;
        private HomeControl _homeControl;
        private ReelsControl _reelsControl;
        private MessengerControl _messengerControl;
        private FriendProfileControl _friendProfileControl;
        private UserControl _pageBeforeFriendProfile;
        private UserControl _currentPage;
        //Hàm hệ thống hỗ trợ bo tròn góc
        [DllImport("Gdi32.dll", EntryPoint = "CreateRoundRectRgn")]
        private static extern IntPtr CreateRoundRectRgn(
        int nLeftRect, int nTopRect, int nRightRect, int nBottomRect, int nWidthEllipse, int nHeightEllipse);
        private readonly Color activeBlue = Color.FromArgb(0, 149, 246);
        private bool _hasUnreadMessage = false;   // Đánh dấu có tin nhắn mới khi đang ở tab khác
        private bool _isConnectingTcp = false;    // Chống gọi kết nối TCP chồng lên nhau
        private Timer _tcpReconnectTimer;         // Tự kiểm tra và kết nối lại TCP mỗi 10 giây

        // Cache chung danh sách bạn bè (chỉ lưu dữ liệu chữ, không lưu ảnh nên tốn rất ít RAM)
        private List<UserSearchResult> _friendsCache;
        private bool _hasFriendsCache = false;
        private int _friendsCacheVersion = 0;      // Tăng mỗi khi cache thay đổi để Profile biết cần vẽ lại hay không
        private int _profileRenderedVersion = -1;
        private Task _initialPreloadTask;          // Giữ tác vụ tải nền ban đầu để không gọi trùng API
        private bool _isRefreshingFriends = false; // Chống gọi làm mới cache bạn bè chồng lên nhau

        public MainForm()
        {
            InitializeComponent();

            // Bo tròn nhẹ 4 góc (14px) cho cả 6 nút
            Button[] allButtons = { Home, Reels, Messenger, Search, Profile, Logout };
            foreach (Button btn in allButtons)
            {
                btn.Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, btn.Width, btn.Height, 14, 14));
            }
            // Giữ nút Logout màu đen mặc định
            Logout.ForeColor = Color.Black;
            Logout.Image = Properties.Resources.ic_logout_line_36;
            //  Gắn sự kiện click cho 5 tab điều hướng
            Home.Click += (s, e) => SelectTab(Home);
            Reels.Click += (s, e) => SelectTab(Reels);
            Messenger.Click += (s, e) => SelectTab(Messenger);
            Search.Click += (s, e) => SelectTab(Search);
            Profile.Click += (s, e) => SelectTab(Profile);
            // Mặc định chọn sẵn Trang chủ khi mở app
            SelectTab(Home);
            Home_Click(Home, EventArgs.Empty);
            // Lắng nghe gói tin toàn app để báo tin nhắn mới dù đang ở bất kỳ tab nào
            TcpChatClient.OnPacketReceived += HandleGlobalPacket;

            // Cứ 10 giây kiểm tra 1 lần: nếu mất kết nối TCP thì tự động thử lại
            _tcpReconnectTimer = new Timer { Interval = 10000 };
            _tcpReconnectTimer.Tick += async (s, e) =>
            {
                if (!DaDonDep && !this.IsDisposed && !TcpChatClient.IsConnected && !_isConnectingTcp)
                    await ConnectTcpOnStartAsync();
            };

            // Sau khi MainForm và Trang chủ đã hiện lên: tạo sẵn MessengerControl ẩn, kết nối TCP nền và tải trước danh sách liên hệ
            this.Shown += (s, e) =>
            {
                if (DaDonDep || this.IsDisposed) return;

                EnsureMessengerControl();
                _tcpReconnectTimer.Start();
                _ = ConnectTcpOnStartAsync();
                _initialPreloadTask = PreloadInitialDataAsync();
            };
        }

        // Tạo sẵn đúng 1 instance MessengerControl (ẩn) để chuyển tab ngay và nhận tin TCP ngay cả khi đang ở Trang chủ
        private void EnsureMessengerControl()
        {
            if (_messengerControl == null || _messengerControl.IsDisposed)
            {
                _messengerControl = new MessengerControl
                {
                    DisableAutoLoad = true, // Lần tải dữ liệu đầu do MainForm preload và truyền vào
                    Dock = DockStyle.Fill,
                    Visible = false
                };
                _messengerControl.FriendsCacheUpdated += UpdateFriendsCacheFromMessenger;
                Content.Controls.Add(_messengerControl);
                // Tạo Handle ngay từ đầu để OnIncomingChatPacket không bị bỏ qua khi chưa mở tab Tin nhắn
                var _ = _messengerControl.Handle;
            }
        }

        // Tạo sẵn ProfileControl với chế độ dùng chung cache bạn bè từ MainForm
        private void EnsureProfileControl()
        {
            if (_profileControl == null || _profileControl.IsDisposed)
            {
                _profileControl = new ProfileControl(true);
                _profileControl.FriendProfileRequested += ShowFriendProfile;
                _profileControl.FriendsCacheUpdated += UpdateFriendsCacheFromProfile;
                _profileControl.FriendsRefreshRequested += HandleProfileFriendsRefreshRequested;
            }
        }

        // Tải trước song song danh sách bạn bè và tin nhắn mới nhất ngay ở nền khi vừa mở MainForm
        private async Task PreloadInitialDataAsync(bool showError = false)
        {
            if (string.IsNullOrWhiteSpace(SupabaseAuthService.CurrentUserId))
                return;

            try
            {
                // Lưu phiên bản cache bạn bè tại thời điểm bắt đầu tải nền
                int startVersion = _friendsCacheVersion;

                var friendsTask = SupabaseFriendService.GetFriendsAsync();
                var latestTask = SupabaseChatService.GetLatestMessagesMapAsync();
                await Task.WhenAll(friendsTask, latestTask);

                if (this.IsDisposed || DaDonDep) return;

                // PHẢI kiểm tra TRƯỚC khi gán _friendsCache và tăng _friendsCacheVersion
                // Nếu cache đã được cập nhật mới hơn trong lúc tải nền thì không ghi đè bằng dữ liệu cũ
                if (_friendsCacheVersion != startVersion)
                {
                    // Riêng Messenger nếu chưa từng nạp lần đầu thì nạp bằng _friendsCache MỚI NHẤT
                    if (_messengerControl != null && !_messengerControl.IsDisposed && !_messengerControl.HasLoadedInitialData)
                    {
                        await _messengerControl.ApplyInitialDataAsync(_friendsCache, latestTask.Result);
                    }
                    return;
                }

                _friendsCache = friendsTask.Result ?? new List<UserSearchResult>();
                _hasFriendsCache = true;
                _friendsCacheVersion++;

                // Nếu người dùng đã kịp bấm Profile trước lúc tải nền xong thì cập nhật ngay, không chờ tải avatar bên Messenger
                if (_profileControl != null && !_profileControl.IsDisposed && _profileRenderedVersion != _friendsCacheVersion)
                {
                    _profileControl.ApplyFriendsData(_friendsCache);
                    _profileRenderedVersion = _friendsCacheVersion;
                }

                // Đổ dữ liệu đã tải sẵn vào MessengerControl
                if (_messengerControl != null && !_messengerControl.IsDisposed)
                {
                    await _messengerControl.ApplyInitialDataAsync(_friendsCache, latestTask.Result);
                }
            }
            catch (Exception ex)
            {
                if (showError && !this.IsDisposed && !DaDonDep)
                {
                    MessageBox.Show("Không thể tải danh sách bạn bè: " + ex.Message,
                        "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Làm mới lại cache bạn bè từ Supabase và đồng bộ sang cả Profile lẫn Messenger
        private async Task RefreshFriendsCacheAsync()
        {
            if (_isRefreshingFriends || this.IsDisposed || DaDonDep)
                return;

            _isRefreshingFriends = true;
            try
            {
                var friends = await SupabaseFriendService.GetFriendsAsync();
                if (this.IsDisposed || DaDonDep) return;

                _friendsCache = friends ?? new List<UserSearchResult>();
                _hasFriendsCache = true;
                _friendsCacheVersion++;

                if (_profileControl != null && !_profileControl.IsDisposed)
                {
                    _profileControl.ApplyFriendsData(_friendsCache);
                    _profileRenderedVersion = _friendsCacheVersion;
                }

                if (_messengerControl != null && !_messengerControl.IsDisposed && _messengerControl.HasLoadedInitialData)
                {
                    _messengerControl.ApplyFriendsUpdate(_friendsCache);
                }
            }
            catch
            {
                // Bỏ qua lỗi mạng tạm thời, giữ lại cache hiện có
            }
            finally
            {
                _isRefreshingFriends = false;
            }
        }

        private async void HandleProfileFriendsRefreshRequested()
        {
            if (_initialPreloadTask != null && !_initialPreloadTask.IsCompleted)
                await _initialPreloadTask;

            if (!_hasFriendsCache && !this.IsDisposed && !DaDonDep)
                await RefreshFriendsCacheAsync();
        }

        private void UpdateFriendsCacheFromMessenger(List<UserSearchResult> friends)
        {
            if (this.IsDisposed || DaDonDep) return;

            _friendsCache = friends != null ? new List<UserSearchResult>(friends) : new List<UserSearchResult>();
            _hasFriendsCache = true;
            _friendsCacheVersion++;

            if (_profileControl != null && !_profileControl.IsDisposed)
            {
                _profileControl.ApplyFriendsData(_friendsCache);
                _profileRenderedVersion = _friendsCacheVersion;
            }
        }

        private void UpdateFriendsCacheFromProfile(List<UserSearchResult> friends)
        {
            if (this.IsDisposed || DaDonDep) return;

            _friendsCache = friends != null ? new List<UserSearchResult>(friends) : new List<UserSearchResult>();
            _hasFriendsCache = true;
            _friendsCacheVersion++;
            // ProfileControl vừa tự render xong nên đánh dấu cùng phiên bản để khỏi vẽ lặp khi quay lại tab Profile
            _profileRenderedVersion = _friendsCacheVersion;

            if (_messengerControl != null && !_messengerControl.IsDisposed && _messengerControl.HasLoadedInitialData)
            {
                _messengerControl.ApplyFriendsUpdate(_friendsCache);
            }
        }

        // Hàm dùng chung để nhúng và chuyển đổi các trang vào panel bên phải
        // Hàm dùng chung để nhúng và chuyển đổi giữa các trang (UserControl) trong panel Content
        private void ShowPage(UserControl page)
        {
            // Tạm dừng việc tính toán/vẽ lại giao diện để tránh nhấp nháy khi thay đổi nhiều control cùng lúc
            Content.SuspendLayout();

            // Nếu panel Content chưa chứa trang này (lần đầu mở) thì mới thêm vào và cho giãn đầy khung
            if (!Content.Controls.Contains(page))
            {
                page.Dock = DockStyle.Fill;
                Content.Controls.Add(page);
            }

            // Duyệt qua tất cả các control đang nằm trong panel Content
            foreach (Control ctrl in Content.Controls)
            {
                // Bỏ qua đường kẻ ngăn cách (DuongKe) để nó luôn hiển thị ở mép trái
                if (ctrl != DuongKe)
                    // Chỉ hiện (Visible = true) đúng trang được chọn; các trang còn lại bị ẩn (Visible = false)
                    ctrl.Visible = (ctrl == page);
            }

            // Đưa trang được chọn lên lớp trên cùng để đảm bảo hiển thị đúng
            page.BringToFront();
            // Lưu lại trang đang xem hiện tại (dùng cho nút Quay lại từ FriendProfileControl)
            _currentPage = page;
            // Tiếp tục cập nhật và vẽ lại giao diện
            Content.ResumeLayout();
        }

        // Mở trang cá nhân của một người bạn / người dùng được chọn.
        private void ShowFriendProfile(UserSearchResult friend)
        {
            if (friend == null) return;

            // Ghi nhớ trang đang xem để nút "Quay lại" đưa người dùng về đúng chỗ.
            if (_currentPage != null && _currentPage != _friendProfileControl)
                _pageBeforeFriendProfile = _currentPage;

            // Tạo mới để luôn load đúng người được chọn.
            if (_friendProfileControl != null && !_friendProfileControl.IsDisposed)
            {
                Content.Controls.Remove(_friendProfileControl);
                _friendProfileControl.Dispose();
            }

            _friendProfileControl = new FriendProfileControl();
            _friendProfileControl.BackRequested += (s, e) => GoBackFromFriendProfile(false);
            _friendProfileControl.FriendRemoved += (s, e) => GoBackFromFriendProfile(true);

            ShowPage(_friendProfileControl);
            _ = _friendProfileControl.LoadFriendAsync(friend);
        }

        // Quay lại trang trước khi mở trang cá nhân bạn bè.
        private async void GoBackFromFriendProfile(bool forceRefreshFriends = false)
        {
            UserControl target = _pageBeforeFriendProfile;

            if (target == null || target.IsDisposed)
            {
                EnsureProfileControl();
                target = _profileControl;
            }

            ShowPage(target);

            // Nếu vừa hủy kết bạn thì làm mới cache chung cho cả Profile và Messenger
            if (forceRefreshFriends)
            {
                await RefreshFriendsCacheAsync();
            }
            else if (target == _profileControl)
            {
                if (_hasFriendsCache && _profileRenderedVersion != _friendsCacheVersion)
                {
                    _profileControl.ApplyFriendsData(_friendsCache);
                    _profileRenderedVersion = _friendsCacheVersion;
                }
                else if (!_hasFriendsCache)
                {
                    if (_initialPreloadTask != null && !_initialPreloadTask.IsCompleted)
                        await _initialPreloadTask;

                    if (!_hasFriendsCache && !this.IsDisposed && !DaDonDep)
                        await RefreshFriendsCacheAsync();
                }
            }
        }
        private void SelectTab(Button BamNut)
        {
            // Đưa cả 5 tab về trạng thái bình thường: chữ đen thường + icon nét mảnh đen gốc
            Home.ForeColor = Color.Black;
            Home.Font = new Font(Home.Font, FontStyle.Regular);
            Home.Image = Properties.Resources.ic_home_line_36;

            Reels.ForeColor = Color.Black;
            Reels.Font = new Font(Reels.Font, FontStyle.Regular);
            Reels.Image = Properties.Resources.ic_reels_line1;

            Messenger.ForeColor = Color.Black;
            Messenger.Font = new Font(Messenger.Font, FontStyle.Regular);
            Messenger.Image = Properties.Resources.ic_messenger_line;
            // Biểu tượng thông báo tin nhắn
            if (_hasUnreadMessage && BamNut != Messenger)
            {

                Messenger.ForeColor = Color.Crimson;
                Messenger.Font = new Font(Messenger.Font, FontStyle.Bold);
                Messenger.Image = ColorizeIcon(Properties.Resources.ic_messenger_line, Color.Crimson);
            }

            Search.ForeColor = Color.Black;
            Search.Font = new Font(Search.Font, FontStyle.Regular);
            Search.Image = Properties.Resources.ic_search_line;

            Profile.ForeColor = Color.Black;
            Profile.Font = new Font(Profile.Font, FontStyle.Regular);
            Profile.Image = Properties.Resources.ic_profile_line_36;

            // Tô xanh (0, 149, 246) + in đậm chữ + đổi icon đặc (fill) cho tab đang chọn
            BamNut.ForeColor = activeBlue;
            BamNut.Font = new Font(BamNut.Font, FontStyle.Bold);

            if (BamNut == Home)
                BamNut.Image = ColorizeIcon(Properties.Resources.ic_home_fill_36, activeBlue);
            else if (BamNut == Reels)
                BamNut.Image = ColorizeIcon(Properties.Resources.ic_reels_fill1, activeBlue);
            else if (BamNut == Messenger)
                BamNut.Image = ColorizeIcon(Properties.Resources.ic_messenger_fill, activeBlue);
            else if (BamNut == Search)
                BamNut.Image = ColorizeIcon(Properties.Resources.ic_search_fill, activeBlue);
            else if (BamNut == Profile)
                BamNut.Image = ColorizeIcon(Properties.Resources.ic_profile_fill_36, activeBlue);
        }
        private Bitmap ColorizeIcon(Image original, Color targetColor)
        {
            Bitmap bmp = new Bitmap(original.Width, original.Height);
            float r = targetColor.R / 255f;
            float g = targetColor.G / 255f;
            float b = targetColor.B / 255f;

            float[][] matrix = {
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 0, 0},
                new float[] {0, 0, 0, 1, 0},
                new float[] {r, g, b, 0, 1}
            };

            using (Graphics gr = Graphics.FromImage(bmp))
            using (ImageAttributes attr = new ImageAttributes())
            {
                attr.SetColorMatrix(new ColorMatrix(matrix));
                gr.DrawImage(original,
                    new Rectangle(0, 0, original.Width, original.Height),
                    0, 0, original.Width, original.Height,
                    GraphicsUnit.Pixel, attr);
            }
            return bmp;
        }

        // Hàm xử lí kết nối TCP, và xử lí nhận tin nhắn 
        private async Task ConnectTcpOnStartAsync()
        {
            // Đã kết nối rồi hoặc đang kết nối dở thì bỏ qua
            if (DaDonDep || this.IsDisposed || TcpChatClient.IsConnected || _isConnectingTcp)
                return;

            if (string.IsNullOrWhiteSpace(SupabaseAuthService.CurrentUserId))
                return;

            _isConnectingTcp = true;
            try
            {
                await TcpChatClient.ConnectAsync(SupabaseAuthService.CurrentUserId);
            }
            catch
            {
                // Bỏ qua nếu server chưa bật, Timer sẽ tự thử lại sau 10 giây
            }
            finally
            {
                _isConnectingTcp = false;
            }
        }

        private void HandleGlobalPacket(SocketPacket packet)
        {

            if (packet == null || this.IsDisposed || !this.IsHandleCreated)
                return;

            // Chỉ quan tâm tin nhắn mới gửi đến
            if (packet.Type != "CHAT_MSG")
                return;

            // Đang ở luồng nền của TCP thì chuyển về luồng giao diện (UI thread)
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => HandleGlobalPacket(packet)));
                return;
            }
            // Cập nhật dòng tin nhắn cuối, in đậm và đẩy lên đầu nếu MessengerControl đã được khởi tạo
            if (_messengerControl != null && !_messengerControl.IsDisposed)
            {
                _messengerControl.OnIncomingChatPacket(packet);
            }

            // Nếu người dùng KHÔNG đang mở tab Tin nhắn -> bật thông báo trên nút Messenger
            if (_currentPage != _messengerControl || _messengerControl == null || !_messengerControl.Visible)
            {
                _hasUnreadMessage = true;
                UpdateMessengerBadge();
            }
        }

        private void UpdateMessengerBadge()
        {
            Messenger.Text = _hasUnreadMessage ? "  Tin nhắn ●" : "  Tin nhắn";
            if (_hasUnreadMessage && _currentPage != _messengerControl)
            {
                Messenger.ForeColor = Color.Crimson;
                Messenger.Font = new Font(Messenger.Font, FontStyle.Bold);
                Messenger.Image = ColorizeIcon(Properties.Resources.ic_messenger_line, Color.Crimson);
            }
        }


        bool NhanNutDangXuat = false;

        bool DaDonDep = false;


        // Hàm dọn dẹp và cập nhật offline lên Supabase
        private async Task DonDepVaDangXuatSupabaseAsync()
        {
            //Dọn dẹp timer khi đăng xuất
            _tcpReconnectTimer?.Stop();
            _tcpReconnectTimer?.Dispose();
            _tcpReconnectTimer = null;
            TcpChatClient.OnPacketReceived -= HandleGlobalPacket;
            // đóng luồng tin nhắn
            TcpChatClient.Disconnect();

            // Gỡ đăng ký sự kiện và giải phóng cache bạn bè khi đăng xuất
            if (_messengerControl != null)
                _messengerControl.FriendsCacheUpdated -= UpdateFriendsCacheFromMessenger;
            if (_profileControl != null)
            {
                _profileControl.FriendsCacheUpdated -= UpdateFriendsCacheFromProfile;
                _profileControl.FriendsRefreshRequested -= HandleProfileFriendsRefreshRequested;
            }
            _friendsCache = null;
            _hasFriendsCache = false;
            _friendsCacheVersion = 0;
            _profileRenderedVersion = -1;

            _friendProfileControl?.Dispose();
            _messengerControl?.Dispose();
            _homeControl?.Dispose();
            _reelsControl?.Dispose();
            _search?.Dispose();
            _profileControl?.Dispose();

            // Gửi lệnh cập nhật offline + hủy token lên Supabase, tối đa 5s để tránh treo app
            Task signOutTask = SupabaseAuthService.SignOutAsync();
            await Task.WhenAny(signOutTask, Task.Delay(5000));
        }

        private void Logout_Click(object sender, EventArgs e)
        {
            DialogResult DangXuat = MessageBox.Show(
                "Đăng xuất khỏi tài khoản của bạn?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (DangXuat != DialogResult.Yes) return;

            Logout.Enabled = false;
            Logout.Text = "Đang đăng xuất...";
            this.Cursor = Cursors.WaitCursor;

            NhanNutDangXuat = true;
            this.Close();
        }

        private async void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DaDonDep) return;
            e.Cancel = true;
            DaDonDep = true;
            this.Cursor = Cursors.WaitCursor;

            try
            {
                await DonDepVaDangXuatSupabaseAsync();
            }
            finally
            {
                this.Cursor = Cursors.Default;

                if (NhanNutDangXuat)
                {
                    LoginForm Login = new LoginForm();
                    Login.Show();
                    this.Close();
                }
                else
                {
                    Application.Exit();
                }
            }
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!NhanNutDangXuat)
                Application.Exit();
        }

        private async void Home_Click(object sender, EventArgs e)
        {
            bool isFirstInit = (_homeControl == null);
            if (isFirstInit)
            {
                _homeControl = new HomeControl();
                _homeControl.FriendProfileRequested += ShowFriendProfile;
            }

            ShowPage(_homeControl);

            // Nếu _homeControl đã tồn tại từ trước (bấm lại Trang chủ), cuộn lên đầu & làm mới/trộn Bảng tin
            if (!isFirstInit)
            {
                await _homeControl.RefreshHomeFeedAsync();
            }
        }

        private async void Profile_Click(object sender, EventArgs e)
        {
            EnsureProfileControl();
            ShowPage(_profileControl);

            // Tận dụng cache bạn bè từ MainForm, chỉ vẽ lại khi dữ liệu thay đổi hoặc chưa từng vẽ
            if (_hasFriendsCache)
            {
                if (_profileRenderedVersion != _friendsCacheVersion)
                {
                    _profileControl.ApplyFriendsData(_friendsCache);
                    _profileRenderedVersion = _friendsCacheVersion;
                }
            }
            else if (_initialPreloadTask != null && !_initialPreloadTask.IsCompleted)
            {
                // Chờ tác vụ tải nền ban đầu xong để tránh gọi trùng GetFriendsAsync()
                await _initialPreloadTask;
                if (!_hasFriendsCache && !_profileControl.IsDisposed && !DaDonDep)
                    await RefreshFriendsCacheAsync();
            }
            else
            {
                await RefreshFriendsCacheAsync();
            }
        }

        private void Search_Click(object sender, EventArgs e)
        {
            if (_search == null)
            {
                _search = new SearchControl();
                _search.UserProfileRequested += ShowFriendProfile;
            }
            ShowPage(_search);
        }

        private async void Messenger_Click(object sender, EventArgs e)
        {
            EnsureMessengerControl();
            bool isAlreadyOnMessenger = (_currentPage == _messengerControl && _messengerControl.Visible);
            _hasUnreadMessage = false;
            UpdateMessengerBadge();

            // Đang ở tab Tin nhắn mà bấm lại tab Tin nhắn -> reload cả trang về màn hình chờ
            if (isAlreadyOnMessenger)
            {
                _ = ConnectTcpOnStartAsync();
                await _messengerControl.ReloadAllAsync();
                return;
            }

            // Chuyển trang NGAY LẬP TỨC trước mọi tác vụ mạng để không còn bị delay khi bấm Tin nhắn
            ShowPage(_messengerControl);

            // Thử kết nối lại TCP ở nền (không await để tránh đứng giao diện nếu server chưa bật)
            _ = ConnectTcpOnStartAsync();

            // Nếu dữ liệu tải nền chưa xong thì để tiếp tục chạy; nếu trước đó bị lỗi thì cho thử tải lại
            if (!_messengerControl.HasLoadedInitialData && (_initialPreloadTask == null || _initialPreloadTask.IsCompleted))
            {
                _initialPreloadTask = PreloadInitialDataAsync(true);
            }

            // Chuyển từ tab khác quay lại -> giữ nguyên đoạn chat đang mở và bỏ in đậm báo hiệu tin nhắn chưa đọc
            await _messengerControl.MarkActiveChatAsSeenAsync();
        }

        private void Reels_Click(object sender, EventArgs e)
        {
            if (_reelsControl == null)
            {
                _reelsControl = new ReelsControl();
            }
            ShowPage(_reelsControl);
        }


    }
}
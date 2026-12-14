using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ReelsControl : UserControl
    {
        private readonly List<ReelItem> _reels = new List<ReelItem>();
        private EmbeddedVideoPlayer _player;
        private int _index = 0;
        private int _playToken = 0;
        private bool _loaded = false;
        private bool _loading = false;
        private bool _isLiking = false;
        private bool _isPaused = false;

        // Báo cho MainForm mở trang "Video đã tim"
        public event EventHandler OpenLikedRequested;

        public ReelsControl()
        {
            InitializeComponent();
            this.Resize += (s, e) => CanGiuaKhungChinh();

            UiHelper.StyleCircularAvatar(picAvatar);
            UiHelper.StyleCard(btnLike, radius: 22, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnPrev, radius: 16, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnNext, radius: 16, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnOpenLiked, radius: 16, borderHex: "#FFE1E7");

            // Nhúng control trình phát video (Dock = Fill) vào pnlVideoHost và đưa xuống dưới lớp overlay
            _player = new EmbeddedVideoPlayer
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            pnlVideoHost.Controls.Add(_player);
            _player.SendToBack();

            picAvatar.BringToFront();
            btnLike.BringToFront();
            lblLikeCount.BringToFront();
            btnPrev.BringToFront();
            btnNext.BringToFront();
            lblAuthorName.BringToFront();
            lblTime.BringToFront();
            lblCaption.BringToFront();
            lblEmpty.BringToFront();

            pnlVideoHost.Click += (s, e) => TogglePlayPause();

            this.Disposed += (s, e) =>
            {
                try { _player?.StopMedia(); } catch { }
            };
        }

        private void CanGiuaKhungChinh()
        {
            Card.Left = Math.Max(0, (this.ClientSize.Width - Card.Width) / 2);
            Card.Top = Math.Max(0, (this.ClientSize.Height - Card.Height) / 2);
        }

        // Gọi từ MainForm mỗi khi mở tab Reels
        public async Task RefreshAsync()
        {
            if (_loading) return;

            // Đã có dữ liệu thì chỉ phát tiếp video đang dở
            if (_loaded)
            {
                ResumePlayback();
                return;
            }

            _loading = true;
            ShowStatus("Đang tải video...");
            try
            {
                List<ReelItem> items = await SupabaseReelsService.GetReelsAsync();
                _reels.Clear();
                if (items != null) _reels.AddRange(items);

                if (_reels.Count == 0)
                {
                    _loaded = false;
                    lblTitle.Text = "Video ngắn";
                    SetInfoLabels(null);
                    ShowStatus("Chưa có video nào.\nHãy quay lại sau nhé!");
                }
                else
                {
                    _loaded = true;
                    _index = 0;
                    await ShowCurrentAsync();
                }
            }
            catch (Exception ex)
            {
                _loaded = false;
                ShowStatus("Không tải được video.\n" + ex.Message);
            }
            finally
            {
                _loading = false;
            }
        }

        private async Task ShowCurrentAsync()
        {
            if (_reels.Count == 0) return;

            if (_index < 0) _index = 0;
            if (_index >= _reels.Count) _index = _reels.Count - 1;

            ReelItem item = _reels[_index];
            int token = ++_playToken;

            lblTitle.Text = $"Video ngắn  {_index + 1}/{_reels.Count}";
            SetInfoLabels(item);
            lblLikeCount.Text = item.LikeCount.ToString();
            UpdateLikeButton(item.IsLiked);
            btnPrev.Enabled = _index > 0;
            btnNext.Enabled = _index < _reels.Count - 1;
            HideStatus();

            _ = LoadAvatarAsync(item.AuthorAvatar, token);

            if (string.IsNullOrWhiteSpace(item.VideoUrl))
            {
                ShowStatus("Video này chưa có đường dẫn phát.");
                return;
            }

            try
            {
                // 1. Hiện khung player trước để Windows tạo Handle hoàn chỉnh
                _player.Dock = DockStyle.Fill;
                _player.Visible = true;
                _player.SendToBack();
                _player.EnsureInitialized();

                // 2. Tải về cache cục bộ và kiểm tra dung lượng > 0 byte
                string localFile = await SupabaseHomeService.DownloadVideoToTempAsync(item.VideoUrl);
                if (token != _playToken || IsDisposed) return;

                bool hasValidLocalFile = !string.IsNullOrEmpty(localFile)
                    && File.Exists(localFile)
                    && new FileInfo(localFile).Length > 1024;

                string source = hasValidLocalFile ? localFile : item.VideoUrl;

                // 3. Đẩy lệnh phát sau khi UI đã cập nhật xong handle
                this.BeginInvoke((Action)(() =>
                {
                    if (token != _playToken || IsDisposed) return;
                    _player.SetLoop(true);
                    _player.PlayMedia(source);
                    _isPaused = false;
                }));
            }
            catch (Exception ex)
            {
                if (token == _playToken && !IsDisposed)
                    ShowStatus("Không phát được video.\n" + ex.Message);
            }
        }

        private async Task LoadAvatarAsync(string url, int token)
        {
            try
            {
                Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(url);
                if (token != _playToken || IsDisposed)
                {
                    avatar?.Dispose();
                    return;
                }

                Image old = picAvatar.Image;
                picAvatar.Image = avatar;
                old?.Dispose();
            }
            catch { }
        }

        private void SetInfoLabels(ReelItem item)
        {
            if (item == null)
            {
                lblAuthorName.Text = "";
                lblTime.Text = "";
                lblCaption.Text = "";
                lblLikeCount.Text = "0";
                return;
            }

            lblAuthorName.Text = "@" + (string.IsNullOrWhiteSpace(item.AuthorUsername) ? "nguoidung" : item.AuthorUsername);
            lblTime.Text = SupabaseHomeService.FormatRelativeTime(item.CreatedAt);
            lblCaption.Text = string.IsNullOrWhiteSpace(item.Caption) ? " " : item.Caption;
        }

        private void UpdateLikeButton(bool isLiked)
        {
            btnLike.Text = isLiked ? "♥" : "♡";
            btnLike.ForeColor = isLiked
                ? Color.FromArgb(239, 68, 68) // Đỏ tươi khi đã thả tim
                : Color.White;                // Trắng khi chưa thả tim
        }
        private void ShowStatus(string message)
        {
            lblEmpty.Text = message;
            lblEmpty.Visible = true;
            lblEmpty.BringToFront();
            try { _player.Visible = false; _player.StopMedia(); } catch { }
        }

        private void HideStatus()
        {
            lblEmpty.Visible = false;
        }

        private void TogglePlayPause()
        {
            if (_reels.Count == 0) return;
            try
            {
                if (_isPaused)
                {
                    _player.ResumeMedia();
                    _isPaused = false;
                }
                else
                {
                    _player.PauseMedia();
                    _isPaused = true;
                }
            }
            catch { }
        }

        private async Task ToggleLikeAsync()
        {
            if (_isLiking || _reels.Count == 0) return;

            ReelItem item = _reels[_index];
            _isLiking = true;
            btnLike.Enabled = false;
            try
            {
                ReelLikeResult result = await SupabaseReelsService.ToggleLikeAsync(item.Id);
                if (result != null)
                {
                    item.IsLiked = result.IsLiked;
                    item.LikeCount = result.LikeCount;
                    UpdateLikeButton(item.IsLiked);
                    lblLikeCount.Text = item.LikeCount.ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không thả tim được.\n" + ex.Message,
                    "Reels", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isLiking = false;
                if (!IsDisposed) btnLike.Enabled = true;
            }
        }

        private async Task NavigateAsync(int delta)
        {
            int next = _index + delta;
            if (next < 0 || next >= _reels.Count) return;

            _index = next;
            try { _player.StopMedia(); } catch { }
            await ShowCurrentAsync();
        }

        public void PausePlayback()
        {
            if (_reels.Count == 0) return;
            _isPaused = true;
            try { _player.PauseMedia(); } catch { }
        }

        public void ResumePlayback()
        {
            if (_reels.Count == 0 || !_isPaused) return;
            _isPaused = false;
            try
            {
                if (_player.IsPlaying()) return;
                _player.ResumeMedia();
            }
            catch { }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (this.Visible)
            {
                if (keyData == Keys.Up) { _ = NavigateAsync(-1); return true; }
                if (keyData == Keys.Down) { _ = NavigateAsync(1); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void btnPrev_Click(object sender, EventArgs e)
        {
            await NavigateAsync(-1);
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            await NavigateAsync(1);
        }

        private async void btnLike_Click(object sender, EventArgs e)
        {
            await ToggleLikeAsync();
        }

        private void btnOpenLiked_Click(object sender, EventArgs e)
        {
            OpenLikedRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
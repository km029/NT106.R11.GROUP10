using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class StoryViewerControl : UserControl
    {
        private List<StoryItem> _stories = new List<StoryItem>();
        private int _currentIndex = 0;

        // Danh sách Story của riêng người dùng hiện tại để chia đoạn thanh tiến trình
        private List<StoryItem> _currentUserStories = new List<StoryItem>();
        private int _currentUserStoryIndex = 0;

        private int _elapsedMs = 0;
        private int _totalMs = 5000;
        private bool _isPaused = false;
        private bool _isTransitioning = false;
        private bool _isLiking = false;
        private bool _isCurrentLiked = false;
        private string _tempVideoFile;
        private EmbeddedVideoPlayer _videoPlayer;

        public event Func<Task> StoryDeleted;

        public StoryViewerControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.Selectable | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);

            // Bật DoubleBuffer cho các panel con để tránh nhấp nháy khi vẽ thanh tiến trình
            EnableDoubleBuffer(pnlProgressBar);
            EnableDoubleBuffer(pnlCardTop);
            EnableDoubleBuffer(pnlCard);
            EnableDoubleBuffer(pnlMediaHost);
            EnableDoubleBuffer(picImage);
            EnableDoubleBuffer(pnlStoryBottom);

            UiHelper.StyleCircularAvatar(picAvatar);
            UiHelper.StyleCard(btnClose, radius: 20, borderHex: "#2D2D2D");
            UiHelper.StyleCard(btnPrev, radius: 22, borderHex: "#373737");
            UiHelper.StyleCard(btnNext, radius: 22, borderHex: "#373737");
            UiHelper.StyleCard(lblStoryLikes, radius: 17, borderHex: "#3A3A3A");
            UiHelper.StyleCard(btnLikeStory, radius: 17, borderHex: "#3A3A3A");

            // Nhúng trình phát Windows Media Player ActiveX
            _videoPlayer = new EmbeddedVideoPlayer { Dock = DockStyle.Fill };
            pnlVideoHost.Controls.Add(_videoPlayer);

            pnlProgressBar.Paint += PnlProgressBar_Paint;

            btnClose.Click += (s, e) => CloseViewer();
            this.Click += (s, e) => CloseViewer();
            btnPrev.Click += async (s, e) => await NavigateStoryAsync(-1);
            btnNext.Click += async (s, e) => await NavigateStoryAsync(1);
            btnPause.Click += (s, e) => TogglePause();
            btnDelete.Click += async (s, e) => await DeleteCurrentStoryAsync();
            btnLikeStory.Click += async (s, e) => await ToggleLikeCurrentStoryAsync();

            picImage.Click += async (s, e) => await NavigateStoryAsync(1);
            pnlVideoHost.Click += async (s, e) => await NavigateStoryAsync(1);

            this.Resize += (s, e) => LayoutStage();

            timer.Tick += async (s, e) =>
            {
                if (_isPaused || _isTransitioning) return;

                if (pnlVideoHost.Visible)
                {
                    int actualDurationMs = _videoPlayer.GetDurationMs();
                    if (actualDurationMs > 0)
                        _totalMs = Math.Min(SupabaseHomeService.MaxStoryVideoSeconds * 1000, actualDurationMs);

                    int actualPosMs = _videoPlayer.GetPositionMs();
                    if (actualPosMs > 0)
                        _elapsedMs = actualPosMs;
                    else if (!_videoPlayer.IsPlaying())
                        _elapsedMs += timer.Interval;

                    pnlProgressBar.Invalidate();

                    if (_videoPlayer.HasEnded() || _elapsedMs >= _totalMs)
                        await NavigateStoryAsync(1);
                }
                else
                {
                    _elapsedMs += timer.Interval;
                    pnlProgressBar.Invalidate();

                    if (_elapsedMs >= _totalMs)
                        await NavigateStoryAsync(1);
                }
            };
        }

        private static void EnableDoubleBuffer(Control ctrl)
        {
            if (ctrl == null) return;
            typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(ctrl, true, null);
        }

        private static string GetStoryOwnerKey(StoryItem story)
        {
            if (story == null) return "";
            if (!string.IsNullOrWhiteSpace(story.UserId))
                return story.UserId.Trim().ToLowerInvariant();
            if (!string.IsNullOrWhiteSpace(story.AuthorName))
                return story.AuthorName.Trim().ToLowerInvariant();
            return story.Id ?? "";
        }

        private void UpdateCurrentUserStorySlice()
        {
            if (_currentIndex < 0 || _currentIndex >= _stories.Count)
            {
                _currentUserStories = new List<StoryItem>();
                _currentUserStoryIndex = 0;
                return;
            }

            StoryItem active = _stories[_currentIndex];
            string ownerKey = GetStoryOwnerKey(active);

            _currentUserStories = _stories.FindAll(s => GetStoryOwnerKey(s) == ownerKey);

            int idx = _currentUserStories.FindIndex(s => s.Id == active.Id);
            _currentUserStoryIndex = idx >= 0 ? idx : 0;
        }

        // Căn giữa khung Story theo tỷ lệ 9:16 và đặt 2 nút điều hướng hai bên
        private void LayoutStage()
        {
            int marginV = 28;
            int cardHeight = Math.Max(420, Math.Min(780, this.ClientSize.Height - marginV * 2));
            int cardWidth = Math.Max(340, Math.Min(460, (int)(cardHeight * 0.5625)));

            pnlCard.Size = new Size(cardWidth, cardHeight);
            pnlCard.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - cardWidth) / 2),
                Math.Max(0, (this.ClientSize.Height - cardHeight) / 2)
            );
            pnlCard.PerformLayout();
            pnlMediaHost.PerformLayout();

            UiHelper.StyleCard(pnlCard, radius: 14, borderHex: "#333333");
            UiHelper.StyleCard(lblStoryLikes, radius: 17, borderHex: "#3A3A3A");
            UiHelper.StyleCard(btnLikeStory, radius: 17, borderHex: _isCurrentLiked ? "#8E2E46" : "#3A3A3A");

            int midY = pnlCard.Top + (pnlCard.Height - btnPrev.Height) / 2;
            btnPrev.Location = new Point(Math.Max(12, pnlCard.Left - btnPrev.Width - 18), midY);
            btnNext.Location = new Point(Math.Min(this.ClientSize.Width - btnNext.Width - 12, pnlCard.Right + 18), midY);
        }

        private void PnlProgressBar_Paint(object sender, PaintEventArgs e)
        {
            int count = Math.Max(1, _currentUserStories.Count);
            int gap = 4;
            int totalGap = gap * (count - 1);
            float segWidth = Math.Max(4f, (float)(pnlProgressBar.Width - totalGap) / count);

            using (var bgBrush = new SolidBrush(Color.FromArgb(85, 255, 255, 255)))
            using (var fgBrush = new SolidBrush(Color.White))
            {
                for (int i = 0; i < count; i++)
                {
                    float x = i * (segWidth + gap);
                    e.Graphics.FillRectangle(bgBrush, x, 0, segWidth, pnlProgressBar.Height);

                    if (i < _currentUserStoryIndex)
                    {
                        e.Graphics.FillRectangle(fgBrush, x, 0, segWidth, pnlProgressBar.Height);
                    }
                    else if (i == _currentUserStoryIndex && _totalMs > 0)
                    {
                        float ratio = Math.Min(1f, Math.Max(0f, (float)_elapsedMs / _totalMs));
                        e.Graphics.FillRectangle(fgBrush, x, 0, segWidth * ratio, pnlProgressBar.Height);
                    }
                }
            }
        }

        public async Task OpenAsync(List<StoryItem> allStories, StoryItem selectedStory)
        {
            if (_isTransitioning) return;

            _stories = allStories ?? new List<StoryItem>();
            if (_stories.Count == 0 && selectedStory != null)
                _stories.Add(selectedStory);

            if (_stories.Count == 0) return;

            int idx = _stories.FindIndex(s => s.Id == selectedStory?.Id);
            _currentIndex = idx >= 0 ? idx : 0;
            UpdateCurrentUserStorySlice();

            this.Visible = true;
            this.BringToFront();
            LayoutStage();
            this.Focus();

            await PlayCurrentStoryAsync();
        }

        private async Task NavigateStoryAsync(int delta)
        {
            if (_isTransitioning) return;
            timer.Stop();

            int nextIndex = _currentIndex + delta;
            if (nextIndex < 0)
            {
                _elapsedMs = 0;
                if (pnlVideoHost.Visible) _videoPlayer.RestartMedia();
                pnlProgressBar.Invalidate();
                if (this.Visible && !_isPaused) timer.Start();
                return;
            }
            if (nextIndex >= _stories.Count)
            {
                CloseViewer();
                return;
            }

            _currentIndex = nextIndex;
            await PlayCurrentStoryAsync();
        }

        private static bool IsVideoStory(StoryItem story)
        {
            if (story == null) return false;
            if (string.Equals(story.MediaType, "video", StringComparison.OrdinalIgnoreCase))
                return true;

            string url = (story.MediaUrl ?? "").ToLowerInvariant();
            return url.Contains(".mp4") || url.Contains(".wmv") || url.Contains(".mov") || url.Contains(".avi");
        }

        private async Task PlayCurrentStoryAsync()
        {
            if (_isTransitioning) return;
            _isTransitioning = true;
            btnPrev.Enabled = false;
            btnNext.Enabled = false;

            try
            {
                CleanupMedia();
                if (_currentIndex < 0 || _currentIndex >= _stories.Count) return;
                UpdateCurrentUserStorySlice();

                StoryItem story = _stories[_currentIndex];
                _elapsedMs = 0;
                _isPaused = false;
                _isCurrentLiked = false;
                btnPause.Text = "⏸";

                bool isVideo = IsVideoStory(story);
                int fallbackSec = story.DurationSeconds > 0 ? story.DurationSeconds : (isVideo ? SupabaseHomeService.MaxStoryVideoSeconds : 5);
                _totalMs = Math.Max(1, Math.Min(SupabaseHomeService.MaxStoryVideoSeconds, fallbackSec)) * 1000;

                lblAuthor.Text = story.AuthorName;
                lblTime.Text = SupabaseHomeService.FormatRelativeTime(story.CreatedAt);

                // Phân quyền: chủ tin được xóa và xem tổng lượt thích; người khác thấy nút thả tim
                string myId = SupabaseHomeService.GetCurrentUserId();
                bool isMyStory = !string.IsNullOrEmpty(story.UserId) &&
                                 string.Equals(story.UserId, myId, StringComparison.OrdinalIgnoreCase);

                btnDelete.Visible = isMyStory;
                lblStoryLikes.Visible = isMyStory;
                btnLikeStory.Visible = !isMyStory;

                lblStoryLikes.Text = "❤️ 0 lượt thích";
                UpdateLikeButtonUi();

                _ = LoadStoryLikeInfoAsync(story.Id);

                btnPrev.Visible = _currentIndex > 0;
                btnNext.Visible = _stories.Count > 1;

                picImage.Image?.Dispose();
                picImage.Image = null;
                picImage.Visible = false;
                pnlVideoHost.Visible = false;
                pnlProgressBar.Invalidate();

                Task<Image> avatarTask = SupabaseHomeService.LoadImageFromUrlAsync(story.AuthorAvatar);

                if (isVideo)
                {
                    pnlVideoHost.Visible = true;
                    LayoutStage();
                    pnlVideoHost.CreateControl();
                    _videoPlayer.EnsureInitialized();

                    // Tải video về tệp tạm cục bộ để ActiveX phát mượt và đo chính xác thời lượng
                    string downloaded = await SupabaseHomeService.DownloadVideoToTempAsync(story.MediaUrl);
                    if (IsDisposed || !this.Visible)
                    {
                        ScheduleFileDelete(downloaded);
                        return;
                    }

                    _tempVideoFile = downloaded;
                    string source = (!string.IsNullOrEmpty(_tempVideoFile) && File.Exists(_tempVideoFile))
                        ? _tempVideoFile
                        : story.MediaUrl;

                    int localDurationSec = !string.IsNullOrEmpty(_tempVideoFile)
                        ? SupabaseHomeService.GetVideoDurationSeconds(_tempVideoFile)
                        : 0;
                    if (localDurationSec > 0)
                        _totalMs = Math.Min(SupabaseHomeService.MaxStoryVideoSeconds, localDurationSec) * 1000;

                    _videoPlayer.PlayMedia(source);
                }
                else
                {
                    picImage.Visible = true;
                    Image mediaImg = await SupabaseHomeService.LoadImageFromUrlAsync(story.MediaUrl);
                    if (IsDisposed || !this.Visible) return;
                    picImage.Image = mediaImg;
                }

                Image avatarImg = await avatarTask;
                if (!IsDisposed && avatarImg != null) picAvatar.Image = avatarImg;

                if (this.Visible && !IsDisposed)
                    timer.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không phát được Story: " + ex.Message, "Lỗi Story");
                CloseViewer();
            }
            finally
            {
                _isTransitioning = false;
                if (!IsDisposed)
                {
                    btnPrev.Enabled = true;
                    btnNext.Enabled = true;
                }
            }
        }

        private async Task LoadStoryLikeInfoAsync(string storyId)
        {
            try
            {
                var info = await SupabaseHomeService.GetStoryLikeInfoAsync(storyId);
                if (IsDisposed || _currentIndex < 0 || _currentIndex >= _stories.Count) return;
                if (_stories[_currentIndex].Id != storyId) return;

                _isCurrentLiked = info.IsLiked;
                lblStoryLikes.Text = $"❤️ {info.LikeCount} lượt thích";
                UpdateLikeButtonUi();
            }
            catch { }
        }

        private void UpdateLikeButtonUi()
        {
            btnLikeStory.Text = _isCurrentLiked ? "❤️ Đã thích" : "🤍 Thích";
            btnLikeStory.BackColor = _isCurrentLiked
                ? Color.FromArgb(72, 24, 36)
                : Color.FromArgb(36, 36, 36);
            UiHelper.StyleCard(btnLikeStory, radius: 17, borderHex: _isCurrentLiked ? "#8E2E46" : "#3A3A3A");
        }

        private async Task ToggleLikeCurrentStoryAsync()
        {
            if (_isLiking || _isTransitioning || _currentIndex < 0 || _currentIndex >= _stories.Count) return;
            _isLiking = true;

            try
            {
                StoryItem story = _stories[_currentIndex];
                var res = await SupabaseHomeService.ToggleStoryLikeAsync(story.Id);
                if (IsDisposed) return;

                _isCurrentLiked = res.IsLiked;
                UpdateLikeButtonUi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi thả tim Story");
            }
            finally
            {
                _isLiking = false;
            }
        }

        private void TogglePause()
        {
            if (_isTransitioning) return;
            _isPaused = !_isPaused;
            btnPause.Text = _isPaused ? "▶" : "⏸";

            if (pnlVideoHost.Visible)
            {
                if (_isPaused) _videoPlayer.PauseMedia();
                else _videoPlayer.ResumeMedia();
            }
        }

        private async Task DeleteCurrentStoryAsync()
        {
            if (_isTransitioning || _currentIndex < 0 || _currentIndex >= _stories.Count) return;
            bool wasPaused = _isPaused;
            if (!wasPaused) TogglePause();

            if (MessageBox.Show("Bạn có chắc muốn xóa tin này?", "Xác nhận xóa Story", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                if (!wasPaused && _isPaused) TogglePause();
                return;
            }

            try
            {
                StoryItem target = _stories[_currentIndex];
                await SupabaseHomeService.DeleteStoryAsync(target.Id);
                _stories.RemoveAt(_currentIndex);

                if (StoryDeleted != null) await StoryDeleted.Invoke();

                if (_stories.Count == 0)
                {
                    CloseViewer();
                }
                else
                {
                    if (_currentIndex >= _stories.Count) _currentIndex = _stories.Count - 1;
                    await PlayCurrentStoryAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi xóa Story", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public void CloseViewer()
        {
            CleanupMedia();
            this.Visible = false;
        }

        private void CleanupMedia()
        {
            timer?.Stop();
            _videoPlayer?.StopMedia();

            if (!string.IsNullOrEmpty(_tempVideoFile))
            {
                ScheduleFileDelete(_tempVideoFile);
                _tempVideoFile = null;
            }
        }

        // Trì hoãn xóa tệp tạm 1.5s để Windows Media Player nhả khóa file
        private static void ScheduleFileDelete(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            _ = Task.Run(async () =>
            {
                await Task.Delay(1500);
                try { if (File.Exists(filePath)) File.Delete(filePath); }
                catch { }
            });
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (this.Visible)
            {
                if (keyData == Keys.Escape) { CloseViewer(); return true; }
                if (keyData == Keys.Right) { _ = NavigateStoryAsync(1); return true; }
                if (keyData == Keys.Left) { _ = NavigateStoryAsync(-1); return true; }
                if (keyData == Keys.Space) { TogglePause(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Bọc điều khiển ActiveX Windows Media Player
        private class EmbeddedVideoPlayer : AxHost
        {
            private dynamic _ocx;

            public EmbeddedVideoPlayer() : base("6bf52a52-394a-11d3-b153-00c04f79faa6") { }

            protected override void AttachInterfaces()
            {
                _ocx = GetOcx();
                ApplyPlayerOptions();
            }

            public void EnsureInitialized()
            {
                if (!IsHandleCreated)
                    CreateHandle();
                if (_ocx == null)
                {
                    CreateControl();
                    _ocx = GetOcx();
                }
                ApplyPlayerOptions();
            }

            private void ApplyPlayerOptions()
            {
                try
                {
                    if (_ocx != null)
                    {
                        _ocx.uiMode = "none";
                        _ocx.enableContextMenu = false;
                        _ocx.stretchToFit = true;
                    }
                }
                catch { }
            }

            public void PlayMedia(string pathOrUrl)
            {
                EnsureInitialized();
                if (_ocx == null) return;

                try
                {
                    ApplyPlayerOptions();
                    _ocx.settings.autoStart = true;
                    _ocx.settings.volume = 100;
                    _ocx.URL = pathOrUrl;
                    ApplyPlayerOptions();
                    _ocx.controls.play();
                }
                catch { }
            }

            public int GetDurationMs()
            {
                try
                {
                    if (_ocx?.currentMedia != null)
                    {
                        double sec = _ocx.currentMedia.duration;
                        if (sec > 0) return (int)(sec * 1000);
                    }
                }
                catch { }
                return 0;
            }

            public int GetPositionMs()
            {
                try
                {
                    if (_ocx?.controls != null)
                    {
                        double sec = _ocx.controls.currentPosition;
                        if (sec > 0) return (int)(sec * 1000);
                    }
                }
                catch { }
                return 0;
            }

            public bool IsPlaying()
            {
                // playState: 3 = Playing, 8 = MediaEnded
                try { return _ocx != null && (int)_ocx.playState == 3; }
                catch { return false; }
            }

            public bool HasEnded()
            {
                try { return _ocx != null && (int)_ocx.playState == 8; }
                catch { return false; }
            }

            public void RestartMedia()
            {
                try
                {
                    if (_ocx?.controls != null)
                    {
                        _ocx.controls.currentPosition = 0;
                        _ocx.controls.play();
                    }
                }
                catch { }
            }

            public void PauseMedia()
            {
                try { _ocx?.controls.pause(); } catch { }
            }

            public void ResumeMedia()
            {
                try { _ocx?.controls.play(); } catch { }
            }

            public void StopMedia()
            {
                try
                {
                    if (_ocx != null)
                    {
                        _ocx.controls.stop();
                        _ocx.close();
                    }
                }
                catch { }
            }
        }
    }
}
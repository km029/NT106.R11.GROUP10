using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class ReelsControl : UserControl
    {
        private readonly List<ReelItem> _reels = new List<ReelItem>();
        private EmbeddedVideoPlayer _player;
        private PictureBox _playOverlay;
        private bool _overlayShowPause = false;
        private Timer _overlayTimer;
        private Timer _progressTimer;
        private ToolTip _seekTip;
        private bool _isDraggingSeek = false;
        private int _currentDurationMs = 0;
        private int _currentPositionMs = 0;
        private int _index = 0;
        private int _playToken = 0;
        private bool _loaded = false;
        private bool _loading = false;
        private bool _isLiking = false;
        private bool _isPaused = false;

        // Báo cho MainForm mở trang "Video đã tim"
        public event EventHandler OpenLikedRequested;

        // Báo cho MainForm mở trang cá nhân của tác giả video
        internal event EventHandler<UserSearchResult> OpenProfileRequested;

        public ReelsControl()   
        {
            InitializeComponent();
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
            this.Resize += (s, e) => CanGiuaKhungChinh();

            UiHelper.StyleCircularAvatar(picAvatar);
            UiHelper.StyleCard(btnLike, radius: 22, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnPrev, radius: 16, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnNext, radius: 16, borderHex: "#2A2F38");
            UiHelper.StyleCard(btnDelete, radius: 16, borderHex: "#FECACA");
            UiHelper.StyleCard(btnUpload, radius: 16, borderHex: "#0095F6");
            UiHelper.StyleCard(btnOpenLiked, radius: 16, borderHex: "#FFE1E7");

            btnLike.Font = new Font("Segoe UI Symbol", 15F, FontStyle.Regular);
            btnLike.TextAlign = ContentAlignment.MiddleCenter;
            btnDelete.Visible = false;

            _player = new EmbeddedVideoPlayer
            {
                Dock = DockStyle.Fill,
                Visible = false
            };
            pnlVideoHost.Controls.Add(_player);
            _player.SendToBack();

            InitPlayOverlay();
            InitProgressBar();

            picAvatar.BringToFront();
            btnLike.BringToFront();
            lblLikeCount.BringToFront();
            btnPrev.BringToFront();
            btnNext.BringToFront();
            btnDelete.BringToFront();
            lblAuthorName.BringToFront();
            lblTime.BringToFront();
            lblDuration.BringToFront();
            picProgressBar.BringToFront();
            lblCaption.BringToFront();
            lblEmpty.BringToFront();

            // Click vào avatar hoặc @username để mở trang cá nhân
            picAvatar.Cursor = Cursors.Hand;
            lblAuthorName.Cursor = Cursors.Hand;
            picAvatar.Click += (s, e) => OpenAuthorProfile();
            lblAuthorName.Click += (s, e) => OpenAuthorProfile();

            pnlVideoHost.Click += (s, e) => TogglePlayPause();
            _player.Click += (s, e) => TogglePlayPause();

            this.Disposed += (s, e) =>
            {
                try { _overlayTimer?.Stop(); _overlayTimer?.Dispose(); } catch { }
                try { _player?.StopMedia(); } catch { }
                try { _progressTimer?.Stop(); _progressTimer?.Dispose(); _seekTip?.Dispose(); } catch { }
            };
        }

        private void OpenAuthorProfile()
        {
            if (_reels.Count == 0 || _index < 0 || _index >= _reels.Count) return;

            ReelItem item = _reels[_index];
            if (string.IsNullOrWhiteSpace(item.UserId)) return;

            PausePlayback();

            var targetUser = new UserSearchResult
            {
                Id = item.UserId,
                Username = item.AuthorUsername,
                DisplayName = item.AuthorName,
                AvatarUrl = item.AuthorAvatar
            };

            OpenProfileRequested?.Invoke(this, targetUser);
        }

        private void InitPlayOverlay()
        {
            _playOverlay = new PictureBox
            {
                Size = new Size(76, 76),
                Location = new Point((pnlVideoHost.Width - 76) / 2, (pnlVideoHost.Height - 76) / 2),
                BackColor = Color.FromArgb(24, 24, 28),
                Cursor = Cursors.Hand,
                Visible = false
            };

            using (var gp = new GraphicsPath())
            {
                gp.AddEllipse(0, 0, _playOverlay.Width, _playOverlay.Height);
                _playOverlay.Region = new Region(gp);
            }

            _playOverlay.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (var bg = new SolidBrush(Color.FromArgb(32, 34, 40)))
                {
                    e.Graphics.FillEllipse(bg, 0, 0, _playOverlay.Width - 1, _playOverlay.Height - 1);
                }

                int cx = _playOverlay.Width / 2;
                int cy = _playOverlay.Height / 2;
                using (var white = new SolidBrush(Color.White))
                {
                    if (_overlayShowPause)
                    {
                        e.Graphics.FillRectangle(white, cx - 12, cy - 15, 8, 30);
                        e.Graphics.FillRectangle(white, cx + 4, cy - 15, 8, 30);
                    }
                    else
                    {
                        using (var tri = new GraphicsPath())
                        {
                            tri.AddPolygon(new[]
                            {
                                new Point(cx - 10, cy - 16),
                                new Point(cx - 10, cy + 16),
                                new Point(cx + 18, cy)
                            });
                            e.Graphics.FillPath(white, tri);
                        }
                    }
                }
            };

            _playOverlay.Click += (s, e) => TogglePlayPause();
            pnlVideoHost.Controls.Add(_playOverlay);
            _playOverlay.BringToFront();

            _overlayTimer = new Timer { Interval = 1200 };
            _overlayTimer.Tick += (s, e) =>
            {
                _overlayTimer.Stop();
                if (_playOverlay != null && !_playOverlay.IsDisposed)
                    _playOverlay.Visible = false;
            };
        }

        private void InitProgressBar()
        {
            picProgressBar.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int trackY = picProgressBar.Height / 2 - 2;
                int trackH = 4;
                int pad = 6;
                int usableW = Math.Max(1, picProgressBar.Width - pad * 2);

                using (var trackBrush = new SolidBrush(Color.FromArgb(203, 213, 225)))
                {
                    e.Graphics.FillRectangle(trackBrush, pad, trackY, usableW, trackH);
                }

                float ratio = (_currentDurationMs > 0)
                    ? Math.Max(0f, Math.Min(1f, (float)_currentPositionMs / _currentDurationMs))
                    : 0f;
                int fillW = (int)(usableW * ratio);

                using (var fillBrush = new SolidBrush(Color.FromArgb(15, 23, 42)))
                {
                    if (fillW > 0)
                        e.Graphics.FillRectangle(fillBrush, pad, trackY, fillW, trackH);
                }

                int thumbSize = 12;
                int thumbX = pad + fillW - thumbSize / 2;
                int thumbY = picProgressBar.Height / 2 - thumbSize / 2;
                using (var thumbFill = new SolidBrush(Color.White))
                using (var thumbPen = new Pen(Color.FromArgb(15, 23, 42), 1.8f))
                {
                    e.Graphics.FillEllipse(thumbFill, thumbX, thumbY, thumbSize, thumbSize);
                    e.Graphics.DrawEllipse(thumbPen, thumbX, thumbY, thumbSize, thumbSize);
                }
            };

            _seekTip = new ToolTip { InitialDelay = 100, ReshowDelay = 50 };

            picProgressBar.MouseDown += (s, e) =>
            {
                if (e.Button != MouseButtons.Left || _currentDurationMs <= 0) return;
                _isDraggingSeek = true;
                SeekByMouseX(e.X);
            };

            picProgressBar.MouseMove += (s, e) =>
            {
                if (_currentDurationMs <= 0) return;
                int pad = 6;
                int usableW = Math.Max(1, picProgressBar.Width - pad * 2);
                float ratio = Math.Max(0f, Math.Min(1f, (float)(e.X - pad) / usableW));
                int hoverMs = (int)(_currentDurationMs * ratio);
                _seekTip.SetToolTip(picProgressBar, FormatTimeMs(hoverMs));

                if (_isDraggingSeek)
                    SeekByMouseX(e.X);
            };

            picProgressBar.MouseUp += (s, e) => _isDraggingSeek = false;

            _progressTimer = new Timer { Interval = 150 };
            _progressTimer.Tick += (s, e) =>
            {
                if (IsDisposed || !Visible || _isDraggingSeek || _reels.Count == 0) return;

                int dur = _player.GetDurationMs();
                int pos = _player.GetPositionMs();
                if (dur > 0)
                {
                    _currentDurationMs = dur;
                    _currentPositionMs = Math.Max(0, Math.Min(dur, pos));
                    lblDuration.Text = $"{FormatTimeMs(_currentPositionMs)} / {FormatTimeMs(_currentDurationMs)}";
                    picProgressBar.Invalidate();
                }
            };
            _progressTimer.Start();
        }

        private void SeekByMouseX(int mouseX)
        {
            if (_currentDurationMs <= 0) return;
            int pad = 6;
            int usableW = Math.Max(1, picProgressBar.Width - pad * 2);
            float ratio = Math.Max(0f, Math.Min(1f, (float)(mouseX - pad) / usableW));
            int targetMs = (int)(_currentDurationMs * ratio);
            _currentPositionMs = targetMs;
            _player?.SeekTo(targetMs);
            lblDuration.Text = $"{FormatTimeMs(_currentPositionMs)} / {FormatTimeMs(_currentDurationMs)}";
            picProgressBar.Invalidate();
        }

        private static string FormatTimeMs(int ms)
        {
            if (ms < 0) ms = 0;
            TimeSpan t = TimeSpan.FromMilliseconds(ms);
            return t.TotalHours >= 1
                ? $"{(int)t.TotalHours}:{t.Minutes:D2}:{t.Seconds:D2}"
                : $"{(int)t.TotalMinutes}:{t.Seconds:D2}";
        }

        private void CanGiuaKhungChinh()
        {
            Card.Left = Math.Max(0, (this.ClientSize.Width - Card.Width) / 2);
            Card.Top = Math.Max(0, (this.ClientSize.Height - Card.Height) / 2);
        }

        public async Task RefreshAsync()
        {
            if (_loading) return;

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
                    btnDelete.Visible = false;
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

        public void SyncLikeState(ReelItem updatedItem)
        {
            if (updatedItem == null || _reels.Count == 0) return;

            ReelItem target = _reels.Find(r => r.Id == updatedItem.Id);
            if (target == null) return;

            target.IsLiked = updatedItem.IsLiked;
            target.LikeCount = updatedItem.LikeCount;

            if (_reels[_index].Id == updatedItem.Id)
            {
                UpdateLikeButton(target.IsLiked);
                lblLikeCount.Text = target.LikeCount.ToString();
            }
        }

        private async Task UploadReelAsync()
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn video MP4 để đăng";
                ofd.Filter = "Video MP4 (*.mp4)|*.mp4";
                if (ofd.ShowDialog(this) != DialogResult.OK) return;

                if (!ShowUploadDialog(Path.GetFileName(ofd.FileName), out string caption, out string privacy))
                    return;

                btnUpload.Enabled = false;
                btnUpload.Text = "Đang đăng...";
                PausePlayback();
                try
                {
                    ReelItem created = await SupabaseReelsService.CreateReelAsync(ofd.FileName, caption, privacy);
                    if (created != null)
                    {
                        _reels.Insert(0, created);
                        _loaded = true;
                        _index = 0;
                        await ShowCurrentAsync();
                        MessageBox.Show(this, "Đăng video thành công!", "Reels",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Không đăng được video.\n" + ex.Message, "Reels",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    ResumePlayback();
                }
                finally
                {
                    if (!IsDisposed)
                    {
                        btnUpload.Enabled = true;
                        btnUpload.Text = "+ Đăng video";
                    }
                }
            }
        }

        private bool ShowUploadDialog(string fileName, out string caption, out string privacy)
        {
            caption = "";
            privacy = "public";

            using (var dlg = new Form())
            {
                dlg.Text = "Đăng video Reels mới";
                dlg.Size = new Size(400, 290);
                dlg.StartPosition = FormStartPosition.CenterParent;
                dlg.FormBorderStyle = FormBorderStyle.FixedDialog;
                dlg.MaximizeBox = false;
                dlg.MinimizeBox = false;
                dlg.BackColor = Color.White;

                var lblFile = new Label
                {
                    Text = "File: " + fileName,
                    Location = new Point(20, 16),
                    Size = new Size(344, 22),
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(31, 41, 55),
                    AutoEllipsis = true
                };

                var lblCap = new Label
                {
                    Text = "Mô tả video:",
                    Location = new Point(20, 46),
                    Size = new Size(120, 20),
                    Font = new Font("Segoe UI", 9F)
                };

                var txtCaption = new TextBox
                {
                    Location = new Point(20, 68),
                    Size = new Size(344, 72),
                    Multiline = true,
                    Font = new Font("Segoe UI", 9.5F)
                };

                var lblPri = new Label
                {
                    Text = "Quyền riêng tư:",
                    Location = new Point(20, 152),
                    Size = new Size(110, 24),
                    Font = new Font("Segoe UI", 9F)
                };

                var cboPrivacy = new ComboBox
                {
                    Location = new Point(135, 150),
                    Size = new Size(229, 26),
                    DropDownStyle = ComboBoxStyle.DropDownList,
                    Font = new Font("Segoe UI", 9F)
                };
                cboPrivacy.Items.Add("Công khai (public)");
                cboPrivacy.Items.Add("Riêng tư (private)");
                cboPrivacy.SelectedIndex = 0;

                var btnPost = new Button
                {
                    Text = "Đăng video",
                    Location = new Point(254, 198),
                    Size = new Size(110, 34),
                    BackColor = Color.FromArgb(0, 149, 246),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    DialogResult = DialogResult.OK
                };
                btnPost.FlatAppearance.BorderSize = 0;

                var btnCancel = new Button
                {
                    Text = "Hủy",
                    Location = new Point(164, 198),
                    Size = new Size(80, 34),
                    BackColor = Color.FromArgb(243, 244, 246),
                    FlatStyle = FlatStyle.Flat,
                    DialogResult = DialogResult.Cancel
                };
                btnCancel.FlatAppearance.BorderSize = 0;

                dlg.Controls.AddRange(new Control[] { lblFile, lblCap, txtCaption, lblPri, cboPrivacy, btnCancel, btnPost });
                dlg.AcceptButton = btnPost;
                dlg.CancelButton = btnCancel;

                if (dlg.ShowDialog(this) != DialogResult.OK) return false;

                caption = txtCaption.Text.Trim();
                privacy = cboPrivacy.SelectedIndex == 1 ? "private" : "public";
                return true;
            }
        }

        private async Task DeleteCurrentReelAsync()
        {
            if (_reels.Count == 0) return;

            ReelItem item = _reels[_index];
            if (!SupabaseReelsService.IsOwnedByCurrentUser(item)) return;

            DialogResult confirm = MessageBox.Show(
                this,
                "Bạn có chắc muốn xóa video này không?",
                "Xác nhận xóa video",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            btnDelete.Enabled = false;
            try
            {
                try { _player.StopMedia(); } catch { }
                await SupabaseReelsService.DeleteReelAsync(item.Id, item.VideoUrl);

                _reels.RemoveAt(_index);
                if (_reels.Count == 0)
                {
                    _loaded = false;
                    lblTitle.Text = "Video ngắn";
                    SetInfoLabels(null);
                    btnDelete.Visible = false;
                    ShowStatus("Chưa có video nào.\nHãy quay lại sau nhé!");
                }
                else
                {
                    if (_index >= _reels.Count) _index = _reels.Count - 1;
                    await ShowCurrentAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không xóa được video.\n" + ex.Message,
                    "Reels", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed) btnDelete.Enabled = true;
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
            btnDelete.Visible = SupabaseReelsService.IsOwnedByCurrentUser(item);
            HideStatus();
            _currentPositionMs = 0;
            _currentDurationMs = 0;
            lblDuration.Text = "0:00 / 0:00";
            picProgressBar.Invalidate();
            _overlayTimer?.Stop();
            if (_playOverlay != null) _playOverlay.Visible = false;

            _ = LoadAvatarAsync(item.AuthorAvatar, token);

            if (string.IsNullOrWhiteSpace(item.VideoUrl))
            {
                ShowStatus("Video này chưa có đường dẫn phát.");
                return;
            }

            try
            {
                _player.Dock = DockStyle.Fill;
                _player.Visible = true;
                _player.SendToBack();
                _player.EnsureInitialized();

                string localMp4 = await DownloadMp4ToCacheAsync(item.VideoUrl);
                if (token != _playToken || IsDisposed) return;

                string source = (!string.IsNullOrEmpty(localMp4) && File.Exists(localMp4) && new FileInfo(localMp4).Length > 1024)
                    ? localMp4
                    : item.VideoUrl;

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

        private static async Task<string> DownloadMp4ToCacheAsync(string url)
        {
            if (string.IsNullOrWhiteSpace(url)) return null;
            string cleanUrl = url.Trim().Trim('"');
            if (File.Exists(cleanUrl)) return cleanUrl;

            string cacheDir = Path.Combine(Path.GetTempPath(), "nt106_reels_cache");
            Directory.CreateDirectory(cacheDir);

            string hash;
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(cleanUrl));
                hash = BitConverter.ToString(bytes).Replace("-", "").Substring(0, 16);
            }

            string targetPath = Path.Combine(cacheDir, hash + ".mp4");
            if (File.Exists(targetPath) && new FileInfo(targetPath).Length > 1024)
                return targetPath;

            string tempPath = targetPath + ".downloading";
            try
            {
                using (var wc = new WebClient())
                {
                    await wc.DownloadFileTaskAsync(new Uri(cleanUrl), tempPath);
                }

                if (File.Exists(tempPath) && new FileInfo(tempPath).Length > 1024)
                {
                    if (File.Exists(targetPath)) File.Delete(targetPath);
                    File.Move(tempPath, targetPath);
                    return targetPath;
                }
            }
            catch
            {
                try { if (File.Exists(tempPath)) File.Delete(tempPath); } catch { }
            }

            return null;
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
                ? Color.FromArgb(239, 68, 68)
                : Color.FromArgb(55, 65, 81);
        }

        private void ShowStatus(string message)
        {
            _overlayTimer?.Stop();
            if (_playOverlay != null) _playOverlay.Visible = false;
            lblEmpty.Text = message;
            lblEmpty.Visible = true;
            lblEmpty.BringToFront();
            try { _player.Visible = false; _player.StopMedia(); } catch { }
        }

        private void HideStatus()
        {
            lblEmpty.Visible = false;
        }

        public void TogglePlayPause()
        {
            if (_reels.Count == 0) return;
            try
            {
                if (_isPaused)
                {
                    _player.ResumeMedia();
                    _isPaused = false;
                    _overlayShowPause = false;
                }
                else
                {
                    _player.PauseMedia();
                    _isPaused = true;
                    _overlayShowPause = true;
                }

                if (_playOverlay != null)
                {
                    _playOverlay.Visible = true;
                    _playOverlay.Invalidate();
                    _playOverlay.BringToFront();
                    _overlayTimer.Stop();
                    _overlayTimer.Start();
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

        public async Task NavigateAsync(int delta)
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
            _overlayTimer?.Stop();
            if (_playOverlay != null) _playOverlay.Visible = false;
            try { _player.PauseMedia(); } catch { }
        }

        public void ResumePlayback()
        {
            if (_reels.Count == 0 || !_isPaused) return;
            _isPaused = false;
            _overlayTimer?.Stop();
            if (_playOverlay != null) _playOverlay.Visible = false;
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
                if (keyData == Keys.Space) { TogglePlayPause(); return true; }
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private async void btnUpload_Click(object sender, EventArgs e)
        {
            await UploadReelAsync();
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            await DeleteCurrentReelAsync();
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

        private void lblEmpty_Click(object sender, EventArgs e)
        {
        }
    }
}
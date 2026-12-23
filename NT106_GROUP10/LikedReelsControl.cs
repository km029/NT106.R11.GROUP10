using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class LikedReelsControl : UserControl
    {
        private readonly List<ReelItem> _items = new List<ReelItem>();
        private EmbeddedVideoPlayer _viewerPlayer;
        private ReelItem _viewerItem;
        private int _viewerToken = 0;
        private bool _loading = false;

        // Báo cho MainForm quay lại trang Reels
        public event EventHandler BackRequested;
        // Báo cho MainForm đồng bộ trạng thái tim về ReelsControl
        public event EventHandler<ReelItem> LikeChanged;

        public LikedReelsControl()
        {
            InitializeComponent();

            this.Resize += (s, e) => CanGiuaKhungChinh();
            UiHelper.StyleCard(btnBack, radius: 16, borderHex: "#E4E6EB");
            UiHelper.StyleCard(btnCloseViewer, radius: 15, borderHex: "#2A2F38");

            _viewerPlayer = new EmbeddedVideoPlayer
            {
                Location = new Point(0, 0),
                Size = new Size(360, 640),
                Visible = false
            };
            pnlViewerVideoHost.Controls.Add(_viewerPlayer);

            this.Disposed += (s, e) =>
            {
                try { _viewerPlayer?.StopMedia(); } catch { }
            };
        }

        private void CanGiuaKhungChinh()
        {
            Card.Left = Math.Max(0, (this.ClientSize.Width - Card.Width) / 2);
        }

        // Gọi từ MainForm mỗi lần mở trang Video đã tim
        public async Task RefreshAsync()
        {
            if (_loading) return;
            _loading = true;
            lblCount.Text = "Đang tải...";
            try
            {
                List<ReelItem> items = await SupabaseReelsService.GetLikedReelsAsync();
                _items.Clear();
                if (items != null) _items.AddRange(items);
                RenderList();
            }
            catch (Exception ex)
            {
                _items.Clear();
                RenderList();
                MessageBox.Show(this, "Không tải được danh sách video đã tim.\n" + ex.Message,
                    "Video đã tim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _loading = false;
            }
        }

        private void RenderList()
        {
            flpLikedReels.SuspendLayout();

            while (flpLikedReels.Controls.Count > 0)
            {
                Control old = flpLikedReels.Controls[0];
                flpLikedReels.Controls.RemoveAt(0);
                old.Dispose();
            }

            foreach (ReelItem item in _items)
            {
                LikedReelItemCard card = new LikedReelItemCard(item);
                card.UnlikeRequested += async (s, e) => await UnlikeAsync(card, item);
                card.OpenRequested += async (s, e) => await PlayViewerAsync(item);
                flpLikedReels.Controls.Add(card);
            }

            lblCount.Text = _items.Count + " video";
            lblLikedEmpty.Visible = _items.Count == 0;
            if (lblLikedEmpty.Visible) lblLikedEmpty.BringToFront();

            flpLikedReels.ResumeLayout();
        }

        private async Task UnlikeAsync(LikedReelItemCard card, ReelItem item)
        {
            if (card == null || item == null || card.IsDisposed) return;

            card.SetBusy(true);
            try
            {
                ReelLikeResult result = await SupabaseReelsService.ToggleLikeAsync(item.Id);
                if (result == null) return;

                item.IsLiked = result.IsLiked;
                item.LikeCount = result.LikeCount;
                LikeChanged?.Invoke(this, item);

                if (!result.IsLiked)
                {
                    _items.Remove(item);
                    flpLikedReels.Controls.Remove(card);
                    card.Dispose();

                    lblCount.Text = _items.Count + " video";
                    lblLikedEmpty.Visible = _items.Count == 0;
                    if (lblLikedEmpty.Visible) lblLikedEmpty.BringToFront();

                    if (_viewerItem == item) CloseViewer();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Không bỏ tim được.\n" + ex.Message,
                    "Video đã tim", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!card.IsDisposed) card.SetBusy(false);
            }
        }

        private async Task PlayViewerAsync(ReelItem item)
        {
            if (item == null) return;

            int token = ++_viewerToken;
            _viewerItem = item;

            lblViewerAuthor.Text = "@" + (string.IsNullOrWhiteSpace(item.AuthorUsername) ? "nguoidung" : item.AuthorUsername);
            lblViewerCaption.Text = string.IsNullOrWhiteSpace(item.Caption) ? " " : item.Caption;
            ShowViewerStatus("Đang tải video...");

            pnlViewer.Visible = true;
            pnlViewer.BringToFront();

            if (string.IsNullOrWhiteSpace(item.VideoUrl))
            {
                ShowViewerStatus("Video này chưa có đường dẫn phát.");
                return;
            }

            try
            {
                string localFile = await SupabaseHomeService.DownloadVideoToTempAsync(item.VideoUrl);
                if (token != _viewerToken || IsDisposed || !pnlViewer.Visible) return;

                string source = (!string.IsNullOrEmpty(localFile) && File.Exists(localFile))
                    ? localFile
                    : item.VideoUrl;

                HideViewerStatus();
                _viewerPlayer.Visible = true;
                _viewerPlayer.EnsureInitialized();
                _viewerPlayer.SetLoop(true);
                _viewerPlayer.PlayMedia(source);
            }
            catch (Exception ex)
            {
                if (token == _viewerToken && !IsDisposed)
                    ShowViewerStatus("Không phát được video.\n" + ex.Message);
            }
        }

        private void ShowViewerStatus(string message)
        {
            lblViewerStatus.Text = message;
            lblViewerStatus.Visible = true;
            lblViewerStatus.BringToFront();
            _viewerPlayer.Visible = false;
        }

        private void HideViewerStatus()
        {
            lblViewerStatus.Visible = false;
        }

        public void CloseViewer()
        {
            _viewerToken++;
            _viewerItem = null;
            try { _viewerPlayer.StopMedia(); } catch { }
            _viewerPlayer.Visible = false;
            pnlViewer.Visible = false;
        }

        public void StopPlayback()
        {
            CloseViewer();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            StopPlayback();
            BackRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btnCloseViewer_Click(object sender, EventArgs e)
        {
            CloseViewer();
        }

        private void LikedReelsControl_Load(object sender, EventArgs e)
        {

        }
    }
}
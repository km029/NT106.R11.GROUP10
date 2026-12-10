using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class StoryItemControl : UserControl
    {
        private StoryItem _story;
        private bool _isAddButton = false;
        public event Action<StoryItem> StoryClicked;
        public event Func<Task> StoryUploaded;

        public StoryItemControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            // Bo tròn avatar kèm viền gradient Story
            UiHelper.StyleCircularAvatar(picAvatar, hasStoryRing: true);
            CenterElements();
            this.Resize += (s, e) => CenterElements();

            // Gắn sự kiện click chung cho toàn bộ thẻ
            EventHandler clickHandler = async (s, e) => await HandleClickAsync();
            this.Click += clickHandler;
            picAvatar.Click += clickHandler;
            lblName.Click += clickHandler;
        }

        private void CenterElements()
        {
            if (picAvatar != null)
            {
                picAvatar.Left = (this.ClientSize.Width - picAvatar.Width) / 2;
            }

            if (lblName != null)
            {
                lblName.AutoSize = false;
                lblName.Left = 2;
                lblName.Width = this.ClientSize.Width - 4;
                lblName.Height = 20;
                lblName.TextAlign = ContentAlignment.MiddleCenter;
                lblName.AutoEllipsis = true;
            }
        }

        internal async Task BindAsync(StoryItem story)
        {
            _story = story;
            _isAddButton = false;
            lblName.Text = story.MediaType == "video" ? "▶ " + story.AuthorName : story.AuthorName;
            CenterElements();

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(story.AuthorAvatar);
            if (avatar != null && !IsDisposed)
            {
                picAvatar.Image = avatar;
            }
        }

        internal async Task BindMyAddStoryAsync()
        {
            _isAddButton = true;
            lblName.Text = "+ Đăng tin";
            UiHelper.StyleCircularAvatar(picAvatar, hasStoryRing: false);
            CenterElements();

            Image avatar = await SupabaseHomeService.LoadImageFromUrlAsync(UserSession.AvatarUrl);
            if (avatar != null && !IsDisposed)
            {
                picAvatar.Image = avatar;
            }
        }

        private async Task HandleClickAsync()
        {
            // Trường hợp 1: Mở xem Story
            if (!_isAddButton)
            {
                if (_story != null)
                {
                    StoryClicked?.Invoke(_story);
                }
                return;
            }

            // Trường hợp 2: Chọn ảnh/video và đăng Story mới
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = $"Chọn ảnh hoặc video (tối đa {SupabaseHomeService.MaxStoryVideoSeconds} giây)";
                ofd.Filter = "Ảnh & Video (*.jpg;*.jpeg;*.png;*.mp4;*.mov;*.wmv)|*.jpg;*.jpeg;*.png;*.mp4;*.mov;*.wmv";

                if (ofd.ShowDialog() != DialogResult.OK) return;

                string file = ofd.FileName;
                string ext = Path.GetExtension(file).ToLowerInvariant();
                bool isVideo = (ext == ".mp4" || ext == ".mov" || ext == ".wmv" || ext == ".avi");

                int duration = 5;
                if (isVideo)
                {
                    duration = SupabaseHomeService.GetVideoDurationSeconds(file);
                    if (duration > SupabaseHomeService.MaxStoryVideoSeconds)
                    {
                        MessageBox.Show(
                            $"Video dài {duration} giây, vượt quá giới hạn {SupabaseHomeService.MaxStoryVideoSeconds} giây cho phép!",
                            "Video quá dài", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    if (duration <= 0) duration = 10;
                }

                try
                {
                    lblName.Text = "Đang tải...";
                    string url = await SupabaseHomeService.UploadMediaAsync(file, "stories");
                    await SupabaseHomeService.CreateStoryAsync(url, isVideo ? "video" : "image", duration);

                    if (StoryUploaded != null) await StoryUploaded.Invoke();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi đăng Story", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    lblName.Text = "+ Đăng tin";
                }
            }
        }
    }
}
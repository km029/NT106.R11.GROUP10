using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public partial class HomeControl : UserControl
    {
        private CreatePostBox _createPostBox;
        private CommentBoxControl _commentBox;
        private StoryViewerControl _storyViewer;
        private List<StoryItem> _currentStories = new List<StoryItem>();
        private bool _isLoaded = false;
        private bool _isRefreshing = false;
        private string _lastTopPostId = null;
        private static readonly Random _rng = new Random();

        public HomeControl()
        {
            InitializeComponent();
            this.DoubleBuffered = true;

            Color fbBg = ColorTranslator.FromHtml("#F0F2F5");
            this.BackColor = fbBg;
            flpFeed.BackColor = fbBg;
            pnlRightSidebar.BackColor = fbBg;
            flpFriends.BackColor = fbBg;

            flpFeed.FlowDirection = FlowDirection.TopDown;
            flpFeed.WrapContents = false;
            flpFeed.AutoScroll = true;

            flpFriends.FlowDirection = FlowDirection.TopDown;
            flpFriends.WrapContents = false;
            flpFriends.AutoScroll = true;

            UiHelper.StyleCard(flpStories, radius: 12, borderHex: "#CED0D4");

            _createPostBox = new CreatePostBox();
            _createPostBox.PostCreated += async () => await ReloadFeedOnlyAsync();

            _commentBox = new CommentBoxControl { Visible = false };
            this.Controls.Add(_commentBox);

            _storyViewer = new StoryViewerControl { Visible = false, Dock = DockStyle.Fill };
            _storyViewer.StoryDeleted += async () => await ReloadStoriesOnlyAsync();

            RenderStories(null);
            RenderFeed(null);

            flpFeed.Resize += (s, e) => CenterFeedPosts();
            flpFeed.ControlAdded += (s, e) => CenterFeedPosts();
            this.Resize += (s, e) => CenterCommentBox();
            CenterFeedPosts();
            CenterCommentBox();

            this.ParentChanged += async (s, e) => await TriggerInitialLoadAsync();
            this.VisibleChanged += async (s, e) => await TriggerInitialLoadAsync();
        }

        private async Task TriggerInitialLoadAsync()
        {
            if (DesignMode || _isLoaded || !this.Visible || this.Parent == null) return;
            _isLoaded = true;
            await ReloadAllAsync(shuffleFeed: true);
        }

        private void CenterFeedPosts()
        {
            foreach (Control card in flpFeed.Controls)
            {
                int leftMargin = Math.Max(0, (flpFeed.ClientSize.Width - card.Width) / 2);
                card.Margin = new Padding(leftMargin, 0, 0, 16);
            }
        }

        private void CenterCommentBox()
        {
            if (_commentBox == null) return;
            _commentBox.Location = new Point(
                Math.Max(0, (this.ClientSize.Width - _commentBox.Width) / 2),
                Math.Max(0, (this.ClientSize.Height - _commentBox.Height) / 2)
            );
        }

        private void HomeControl_Load(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Gọi hàm này khi bấm vào nút "Trang chủ" trên menu chính để cuộn lên đầu và làm mới Bảng tin.
        /// </summary>
        public async Task RefreshHomeFeedAsync()
        {
            if (_storyViewer != null && _storyViewer.Visible)
                _storyViewer.CloseViewer();

            if (_commentBox != null && _commentBox.Visible)
                _commentBox.Visible = false;

            ScrollFeedToTop();
            await ReloadAllAsync(shuffleFeed: true);
        }

        private void ScrollFeedToTop()
        {
            if (flpFeed == null || flpFeed.IsDisposed) return;
            flpFeed.AutoScrollPosition = new Point(0, 0);
            if (flpFeed.VerticalScroll.Visible)
            {
                flpFeed.VerticalScroll.Value = 0;
                flpFeed.PerformLayout();
            }
        }

        public async Task ReloadAllAsync(bool shuffleFeed = false)
        {
            if (string.IsNullOrEmpty(SupabaseAuthService.AccessToken) || _isRefreshing) return;
            _isRefreshing = true;

            try
            {
                _ = _createPostBox.LoadMyProfileAsync();

                Task<List<UserSearchResult>> friendsTask = SupabaseFriendService.GetFriendsAsync();
                Task<List<StoryItem>> storiesTask = SupabaseHomeService.GetStoriesAsync();
                Task<List<PostItem>> feedTask = SupabaseHomeService.GetFeedAsync();

                await Task.WhenAll(friendsTask, storiesTask, feedTask);
                if (IsDisposed) return;

                List<PostItem> posts = feedTask.Result ?? new List<PostItem>();
                if (shuffleFeed)
                {
                    posts = MixFeedLikeFacebook(posts);
                }
                else if (posts.Count > 0)
                {
                    _lastTopPostId = posts[0].Id;
                }

                RenderFriends(friendsTask.Result);
                RenderStories(storiesTask.Result);
                RenderFeed(posts);
                ScrollFeedToTop();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu Trang chủ:\n" + ex.Message, "Lỗi Supabase", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                _isRefreshing = false;
            }
        }

        private List<PostItem> MixFeedLikeFacebook(List<PostItem> source)
        {
            if (source == null || source.Count <= 1) return source ?? new List<PostItem>();

            DateTime now = DateTime.UtcNow;

            // Giữ các bài vừa đăng dưới 15 phút ở trên cùng
            var brandNewPosts = source
                .Where(p => (now - p.CreatedAt.ToUniversalTime()).TotalMinutes <= 15)
                .OrderByDescending(p => p.CreatedAt)
                .ToList();

            // Trộn ngẫu nhiên các bài còn lại kết hợp điểm tương tác
            var olderPosts = source
                .Where(p => (now - p.CreatedAt.ToUniversalTime()).TotalMinutes > 15)
                .OrderBy(p =>
                {
                    double engagementBoost = (p.LikeCount * 0.15) + (p.CommentCount * 0.25);
                    return _rng.NextDouble() * 10.0 - Math.Min(3.0, engagementBoost);
                })
                .ToList();

            var mixed = new List<PostItem>(source.Count);
            mixed.AddRange(brandNewPosts);
            mixed.AddRange(olderPosts);

            // Đảm bảo bài đầu tiên sau khi refresh khác với bài đầu tiên trước đó (nếu có >= 2 bài)
            if (mixed.Count >= 2 && !string.IsNullOrEmpty(_lastTopPostId) && mixed[0].Id == _lastTopPostId)
            {
                int swapIdx = _rng.Next(1, mixed.Count);
                var temp = mixed[0];
                mixed[0] = mixed[swapIdx];
                mixed[swapIdx] = temp;
            }

            if (mixed.Count > 0)
                _lastTopPostId = mixed[0].Id;

            return mixed;
        }

        private async Task ReloadFeedOnlyAsync()
        {
            var posts = await SupabaseHomeService.GetFeedAsync();
            if (!IsDisposed) RenderFeed(posts);
        }

        private async Task ReloadStoriesOnlyAsync()
        {
            var stories = await SupabaseHomeService.GetStoriesAsync();
            if (!IsDisposed) RenderStories(stories);
        }

        private void RenderFriends(List<UserSearchResult> friends)
        {
            flpFriends.SuspendLayout();
            flpFriends.Controls.Clear();

            if (friends == null || friends.Count == 0)
            {
                flpFriends.Controls.Add(new Label
                {
                    Text = "Chưa có người liên hệ.",
                    ForeColor = ColorTranslator.FromHtml("#65676B"),
                    Font = new Font("Segoe UI", 9F),
                    AutoSize = true,
                    Padding = new Padding(4, 8, 0, 0)
                });
            }
            else
            {
                foreach (var f in friends)
                {
                    var card = new FriendItemControl();
                    card.Width = Math.Max(220, flpFriends.ClientSize.Width - 12);
                    flpFriends.Controls.Add(card);
                    _ = card.BindAsync(f);
                }
            }

            flpFriends.ResumeLayout();
        }

        private void RenderStories(List<StoryItem> stories)
        {
            var rawList = stories ?? new List<StoryItem>();

            var groupedByUser = rawList
                .GroupBy(s => !string.IsNullOrWhiteSpace(s.UserId)
                    ? s.UserId.Trim().ToLowerInvariant()
                    : (!string.IsNullOrWhiteSpace(s.AuthorName) ? s.AuthorName.Trim().ToLowerInvariant() : s.Id))
                .OrderByDescending(g => g.Max(x => x.CreatedAt))
                .ToList();

            _currentStories = groupedByUser
                .SelectMany(g => g.OrderBy(x => x.CreatedAt))
                .ToList();

            flpStories.SuspendLayout();
            flpStories.Controls.Clear();

            var myStory = new StoryItemControl();
            myStory.StoryUploaded += async () => await ReloadStoriesOnlyAsync();
            flpStories.Controls.Add(myStory);
            _ = myStory.BindMyAddStoryAsync();

            foreach (var group in groupedByUser)
            {
                var orderedUserStories = group.OrderBy(x => x.CreatedAt).ToList();
                StoryItem firstStoryToPlay = orderedUserStories.First();
                StoryItem latestStoryPreview = orderedUserStories.Last();

                var item = new StoryItemControl();
                item.StoryClicked += async (_) => await OpenFullStoryViewerAsync(firstStoryToPlay);
                flpStories.Controls.Add(item);
                _ = item.BindAsync(latestStoryPreview);
            }

            flpStories.ResumeLayout();
        }

        private async Task OpenFullStoryViewerAsync(StoryItem selectedStory)
        {
            Control host = (Control)this.FindForm() ?? this;
            if (_storyViewer.Parent != host)
            {
                _storyViewer.Parent?.Controls.Remove(_storyViewer);
                host.Controls.Add(_storyViewer);
            }
            _storyViewer.Dock = DockStyle.None;
            _storyViewer.Bounds = host.ClientRectangle;
            _storyViewer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            await _storyViewer.OpenAsync(_currentStories, selectedStory);
        }

        private void RenderFeed(List<PostItem> posts)
        {
            flpFeed.SuspendLayout();
            flpFeed.Controls.Clear();

            flpFeed.Controls.Add(_createPostBox);

            if (posts != null)
            {
                foreach (var p in posts)
                {
                    var card = new PostCardControl();
                    card.PostRemoved += (removedCard) =>
                    {
                        flpFeed.Controls.Remove(removedCard);
                        removedCard.Dispose();
                    };
                    card.CommentClicked += async (postItem, syncCardUi) =>
                    {
                        CenterCommentBox();
                        await _commentBox.OpenAsync(postItem, syncCardUi);
                    };
                    flpFeed.Controls.Add(card);
                    _ = card.BindAsync(p);
                }
            }

            flpFeed.ResumeLayout();
            CenterFeedPosts();
        }
    }
}
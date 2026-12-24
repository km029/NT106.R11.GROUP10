using Microsoft.Web.WebView2.WinForms;
using System;
using System.Drawing;
using System.Net;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    public class MediaViewerForm : Form
    {
        private readonly WebView2 _webView;
        private readonly string _mediaUrl;
        private readonly bool _isVideo;

        public MediaViewerForm(string mediaUrl, bool isVideo)
        {
            _mediaUrl = mediaUrl;
            _isVideo = isVideo;

            this.Text = isVideo ? "Xem video" : "Xem ảnh";
            this.Size = new Size(900, 600);
            this.StartPosition = FormStartPosition.CenterParent;
            this.BackColor = Color.Black;
            this.WindowState = FormWindowState.Maximized;

            _webView = new WebView2
            {
                Dock = DockStyle.Fill,
                DefaultBackgroundColor = Color.Black
            };
            this.Controls.Add(_webView);

            this.Load += MediaViewerForm_Load;
            this.FormClosing += (s, e) => _webView.Dispose();
        }

        private async void MediaViewerForm_Load(object sender, EventArgs e)
        {
            try
            {
                await _webView.EnsureCoreWebView2Async();

                string safeUrl = WebUtility.HtmlEncode(_mediaUrl);
                string body = _isVideo
                    ? $"<video src=\"{safeUrl}\" controls autoplay playsinline></video>"
                    : $"<img src=\"{safeUrl}\" />";

                string html = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='utf-8'>
<style>
  html, body {{
    margin: 0;
    padding: 0;
    width: 100%;
    height: 100%;
    background: #000;
    display: flex;
    align-items: center;
    justify-content: center;
    overflow: hidden;
  }}
  video, img {{
    max-width: 100%;
    max-height: 100%;
    outline: none;
  }}
</style>
</head>
<body>
  {body}
</body>
</html>";
                _webView.NavigateToString(html);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không thể mở trình phát video: " + ex.Message,
                    "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                this.Close();
            }
        }
    }
}
using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;

namespace NT106_GROUP10
{
    [DesignerCategory("Code")]
    public class EmbeddedVideoPlayer : UserControl
    {
        private static bool _vlcCoreInitialized = false;
        private static LibVLC _sharedLibVlc;

        private VideoView _videoView;
        private MediaPlayer _mediaPlayer;
        private Media _currentMedia;
        private bool _loop = false;
        private volatile bool _isDisposed = false;
        private readonly VideoClickMessageFilter _clickFilter;

        [DllImport("user32.dll")]
        private static extern bool IsChild(IntPtr hWndParent, IntPtr hWnd);

        public EmbeddedVideoPlayer()
        {
            this.BackColor = Color.Black;
            EnsureInitialized();

            _clickFilter = new VideoClickMessageFilter(this);
            Application.AddMessageFilter(_clickFilter);
        }

        public void EnsureInitialized()
        {
            if (_isDisposed || IsDisposed) return;

            if (!_vlcCoreInitialized)
            {
                Core.Initialize();
                _sharedLibVlc = new LibVLC();
                _vlcCoreInitialized = true;
            }

            if (_mediaPlayer == null)
            {
                _mediaPlayer = new MediaPlayer(_sharedLibVlc);
                _mediaPlayer.EnableMouseInput = false;
                _mediaPlayer.EnableKeyInput = false;
                _mediaPlayer.EndReached += MediaPlayer_EndReached;
            }

            if (_videoView == null)
            {
                _videoView = new VideoView
                {
                    Dock = DockStyle.Fill,
                    BackColor = Color.Black,
                    MediaPlayer = _mediaPlayer
                };
                this.Controls.Add(_videoView);
            }
        }

        private void MediaPlayer_EndReached(object sender, EventArgs e)
        {
            if (!_loop || _isDisposed || IsDisposed) return;

            ThreadPool.QueueUserWorkItem(_ =>
            {
                try
                {
                    if (_loop && !_isDisposed && _currentMedia != null && _mediaPlayer != null && !IsDisposed)
                    {
                        _mediaPlayer.Stop();
                        _mediaPlayer.Play(_currentMedia);
                    }
                }
                catch { }
            });
        }

        public void SetLoop(bool loop)
        {
            _loop = loop;
        }

        public void SetVolume(int volume)
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try
            {
                _mediaPlayer.Volume = Math.Max(0, Math.Min(100, volume));
            }
            catch { }
        }

        public void PlayMedia(string pathOrUrl)
        {
            if (_isDisposed || IsDisposed) return;
            EnsureInitialized();
            if (_mediaPlayer == null || string.IsNullOrWhiteSpace(pathOrUrl)) return;

            pathOrUrl = pathOrUrl.Trim().Trim('"');

            var oldMedia = _currentMedia;
            _currentMedia = File.Exists(pathOrUrl)
                ? new Media(_sharedLibVlc, pathOrUrl, FromType.FromPath)
                : new Media(_sharedLibVlc, pathOrUrl, FromType.FromLocation);

            _mediaPlayer.Volume = 100;
            _mediaPlayer.Play(_currentMedia);

            try { oldMedia?.Dispose(); } catch { }
        }

        public string GetLastErrorOrStatus()
        {
            if (_isDisposed || _mediaPlayer == null) return "MediaPlayer = null";
            return $"State={_mediaPlayer.State}";
        }

        public int GetDurationMs()
        {
            if (_isDisposed || _mediaPlayer == null) return 0;
            try
            {
                if (_mediaPlayer.Length > 0)
                    return (int)_mediaPlayer.Length;
            }
            catch { }
            return 0;
        }

        public int GetPositionMs()
        {
            if (_isDisposed || _mediaPlayer == null) return 0;
            try
            {
                if (_mediaPlayer.Time > 0)
                    return (int)_mediaPlayer.Time;
            }
            catch { }
            return 0;
        }

        public void SeekTo(int positionMs)
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try
            {
                if (_mediaPlayer.IsSeekable)
                {
                    long duration = _mediaPlayer.Length;
                    if (duration > 0)
                    {
                        long target = Math.Max(0, Math.Min(duration, positionMs));
                        _mediaPlayer.Time = target;
                    }
                }
            }
            catch { }
        }

        public bool IsPlaying()
        {
            if (_isDisposed || _mediaPlayer == null) return false;
            return _mediaPlayer.IsPlaying;
        }

        public bool HasEnded()
        {
            if (_isDisposed || _mediaPlayer == null) return false;
            return _mediaPlayer.State == VLCState.Ended;
        }

        public void RestartMedia()
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try
            {
                _mediaPlayer.Time = 0;
                _mediaPlayer.Play();
            }
            catch { }
        }

        public void PauseMedia()
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try { _mediaPlayer.SetPause(true); } catch { }
        }

        public void ResumeMedia()
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try
            {
                if (_mediaPlayer.State == VLCState.Paused)
                    _mediaPlayer.SetPause(false);
                else
                    _mediaPlayer.Play();
            }
            catch { }
        }

        public void StopMedia()
        {
            if (_isDisposed || _mediaPlayer == null) return;
            try
            {
                if (_mediaPlayer.State != VLCState.Stopped && _mediaPlayer.State != VLCState.NothingSpecial)
                    _mediaPlayer.Stop();
            }
            catch { }
        }

        private void RaiseVideoClicked()
        {
            if (!_isDisposed && !IsDisposed)
                OnClick(EventArgs.Empty);
        }

        protected override void Dispose(bool disposing)
        {
            if (!_isDisposed)
            {
                _isDisposed = true;
                _loop = false;

                if (disposing)
                {
                    var mp = _mediaPlayer;
                    _mediaPlayer = null;
                    var media = _currentMedia;
                    _currentMedia = null;
                    var view = _videoView;
                    _videoView = null;

                    try { Application.RemoveMessageFilter(_clickFilter); } catch { }

                    if (mp != null)
                    {
                        try { mp.EndReached -= MediaPlayer_EndReached; } catch { }
                        try { mp.SetPause(true); } catch { }
                    }

                    if (view != null)
                    {
                        try { view.MediaPlayer = null; } catch { }
                        try { view.Dispose(); } catch { }
                    }

                    if (mp != null)
                    {
                        try { mp.Dispose(); } catch { }
                    }

                    if (media != null)
                    {
                        try { media.Dispose(); } catch { }
                    }
                }
            }
            base.Dispose(disposing);
        }

        private sealed class VideoClickMessageFilter : IMessageFilter
        {
            private const int WM_LBUTTONUP = 0x0202;
            private readonly EmbeddedVideoPlayer _owner;

            public VideoClickMessageFilter(EmbeddedVideoPlayer owner)
            {
                _owner = owner;
            }

            public bool PreFilterMessage(ref Message m)
            {
                if (m.Msg == WM_LBUTTONUP && !_owner._isDisposed && !_owner.IsDisposed && _owner.Visible && _owner.IsHandleCreated)
                {
                    if (m.HWnd == _owner.Handle || IsChild(_owner.Handle, m.HWnd))
                    {
                        _owner.BeginInvoke((Action)(() => _owner.RaiseVideoClicked()));
                    }
                }
                return false;
            }
        }
    }
}
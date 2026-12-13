using System;
using System.Windows.Forms;

namespace NT106_GROUP10
{
    /// <summary>
    /// Bọc điều khiển ActiveX Windows Media Player để phát video trong WinForms.
    /// Dùng chung cho Story và Reels (không cần thêm thư viện ngoài).
    /// </summary>
    public class EmbeddedVideoPlayer : AxHost
    {
        private dynamic _ocx;

        // CLSID của Windows Media Player ActiveX (WMPlayer.OCX)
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

        public void SetLoop(bool loop)
        {
            try { _ocx?.settings.setMode("loop", loop); } catch { }
        }

        public void SetVolume(int volume)
        {
            try
            {
                if (_ocx != null)
                    _ocx.settings.volume = Math.Max(0, Math.Min(100, volume));
            }
            catch { }
        }

        public void PlayMedia(string pathOrUrl)
        {
            EnsureInitialized();
            if (_ocx == null || string.IsNullOrWhiteSpace(pathOrUrl)) return;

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

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace NT106_GROUP10
{
    public class ChatVoiceRecorder
    {
        [DllImport("winmm.dll", EntryPoint = "mciSendStringW", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(string command, StringBuilder returnValue, int returnLength, IntPtr winHandle);

        private string _tempWavPath;
        private string _alias;
        public bool IsRecording { get; private set; }
        public DateTime StartedAt { get; private set; }

        public bool Start()
        {
            if (IsRecording) return false;

            _tempWavPath = Path.Combine(Path.GetTempPath(), $"voice_{Guid.NewGuid():N}.wav");
            _alias = $"rec_{Guid.NewGuid():N}";

            int openRes = mciSendString($"open new Type waveaudio Alias {_alias}", null, 0, IntPtr.Zero);
            if (openRes != 0)
            {
                _alias = null;
                return false;
            }

            // Giảm nhẹ chất lượng xuống 16kHz mono để file ghi âm nhỏ, upload nhanh
            mciSendString($"set {_alias} bitspersample 16 channels 1 samplespersec 16000 bytespersec 32000 alignment 2", null, 0, IntPtr.Zero);
            int recRes = mciSendString($"record {_alias}", null, 0, IntPtr.Zero);
            if (recRes != 0)
            {
                mciSendString($"close {_alias}", null, 0, IntPtr.Zero);
                _alias = null;
                return false;
            }

            IsRecording = true;
            StartedAt = DateTime.Now;
            return true;
        }

        public string StopAndSave()
        {
            if (!IsRecording) return null;

            string alias = _alias;
            string path = _tempWavPath;

            if (!string.IsNullOrEmpty(alias))
            {
                mciSendString($"stop {alias}", null, 0, IntPtr.Zero);
                mciSendString($"save {alias} \"{path}\"", null, 0, IntPtr.Zero);
                mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            }

            _alias = null;
            IsRecording = false;

            return (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) ? path : null;
        }

        public void Cancel()
        {
            if (!IsRecording) return;

            string alias = _alias;
            string path = _tempWavPath;

            if (!string.IsNullOrEmpty(alias))
            {
                mciSendString($"stop {alias}", null, 0, IntPtr.Zero);
                mciSendString($"close {alias}", null, 0, IntPtr.Zero);
            }

            _alias = null;
            IsRecording = false;

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try { File.Delete(path); } catch { }
            }
        }
    }
}
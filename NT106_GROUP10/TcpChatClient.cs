using Newtonsoft.Json;
using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace NT106_GROUP10
{
    public class SocketPacket
    {
        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("sender_id")]
        public string SenderId { get; set; }

        [JsonProperty("receiver_id")]
        public string ReceiverId { get; set; }

        [JsonProperty("message_id")]
        public string MessageId { get; set; }

        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("created_at")]
        public string CreatedAt { get; set; }

        [JsonProperty("extra")]
        public string Extra { get; set; }
    }

    internal static class TcpChatClient
    {
        // Đổi 2 hằng số này về "127.0.0.1" và 8888 nếu muốn test server local trên máy
        // 2 hằng số này là server tự dựng bằng Railway trên internet
        public const string DefaultServerHost = "tokaido.proxy.rlwy.net";
        public const int DefaultServerPort = 41672;
        private const int PingIntervalMs = 25000; // Gửi PING mỗi 25 giây để giữ kết nối sống

        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);

        // Thêm volatile để luồng giao diện, ListenLoop và SendPacket luôn đọc đúng trạng thái mới nhất của kết nối
        // (giữ nguyên _connectGeneration không gắn volatile vì đang truyền ref cho Interlocked.Increment)
        private static volatile TcpClient _client;
        private static volatile StreamReader _reader;
        private static volatile StreamWriter _writer;
        private static volatile Timer _pingTimer;
        private static readonly object _sendLock = new object();
        private static Thread _listenThread;
        private static volatile bool _isConnected;
        private static int _connectGeneration; // Đánh số lượt kết nối để tránh luồng cũ ghi đè trạng thái của kết nối mới

        // Sự kiện để ChatBoxControl / Form lắng nghe real-time
        public static event Action<SocketPacket> OnPacketReceived;

        public static bool IsConnected
        {
            get
            {
                var c = _client;
                return _isConnected && c != null && c.Connected;
            }
        }

        public static async Task<bool> ConnectAsync(
            string userId,
            string serverIp = DefaultServerHost,
            int port = DefaultServerPort,
            int timeoutMs = 8000)
        {
            Disconnect();
            int gen = Interlocked.Increment(ref _connectGeneration);
            TcpClient client = new TcpClient();

            try
            {
                // Giới hạn thời gian chờ kết nối để không bị treo lâu nếu mất mạng hoặc server chưa bật
                Task connectTask = client.ConnectAsync(serverIp, port);
                Task finished = await Task.WhenAny(connectTask, Task.Delay(timeoutMs));
                if (finished != connectTask)
                {
                    _ = connectTask.ContinueWith(t => { var _ = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
                    try { client.Close(); } catch { }
                    return false;
                }

                await connectTask;

                // Nếu đã gọi Disconnect() hoặc bắt đầu lượt kết nối khác trong lúc chờ thì đóng socket này
                if (gen != _connectGeneration)
                {
                    try { client.Close(); } catch { }
                    return false;
                }

                client.NoDelay = true;
                NetworkStream stream = client.GetStream();
                var reader = new StreamReader(stream, Utf8NoBom);
                var writer = new StreamWriter(stream, Utf8NoBom) { AutoFlush = true };

                _client = client;
                _reader = reader;
                _writer = writer;
                _isConnected = true;

                // Đăng ký user_id với Server
                if (!TrySendPacket(new SocketPacket
                {
                    Type = "REGISTER",
                    SenderId = userId
                }))
                {
                    if (gen == _connectGeneration)
                        Disconnect();
                    else
                        try { client.Close(); } catch { }
                    return false;
                }

                _listenThread = new Thread(() => ListenLoop(client, reader)) { IsBackground = true };
                _listenThread.Start();

                var pingTimer = new Timer(_ =>
                {
                    if (gen == _connectGeneration && IsConnected)
                    {
                        TrySendPacket(new SocketPacket { Type = "PING" });
                    }
                }, null, PingIntervalMs, PingIntervalMs);

                if (gen == _connectGeneration)
                {
                    _pingTimer = pingTimer;
                }
                else
                {
                    pingTimer.Dispose();
                    return false;
                }

                return true;
            }
            catch
            {
                try { client.Close(); } catch { }
                if (gen == _connectGeneration)
                    _isConnected = false;
                return false;
            }
        }

        private static void ListenLoop(TcpClient client, StreamReader reader)
        {
            try
            {
                string line;
                while (_isConnected && ReferenceEquals(_client, client) && (line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    SocketPacket packet;
                    try
                    {
                        packet = JsonConvert.DeserializeObject<SocketPacket>(line);
                    }
                    catch (JsonException)
                    {
                        continue;
                    }

                    if (packet == null || packet.Type == "PONG") continue;

                    try
                    {
                        OnPacketReceived?.Invoke(packet);
                    }
                    catch
                    {
                        // Tránh lỗi xử lý ở UI làm ngắt vòng lặp nhận gói tin
                    }
                }
            }
            catch
            {
                // Mất kết nối tới Server
            }
            finally
            {
                // Chỉ hạ cờ khi đúng kết nối hiện tại bị ngắt (tránh luồng cũ làm hỏng kết nối mới)
                if (ReferenceEquals(_client, client))
                {
                    _isConnected = false;
                    StopPingTimer();
                }
            }
        }

        public static void SendPacket(SocketPacket packet)
        {
            TrySendPacket(packet);
        }

        private static bool TrySendPacket(SocketPacket packet)
        {
            var writer = _writer;
            if (!IsConnected || writer == null) return false;
            try
            {
                string json = JsonConvert.SerializeObject(packet);
                lock (_sendLock)
                {
                    writer.WriteLine(json);
                }
                return true;
            }
            catch
            {
                // Chỉ hạ cờ mất kết nối khi _writer hiện tại vẫn đúng là writer vừa lỗi,
                // tránh gói tin của kết nối cũ làm rớt nhầm cờ IsConnected của kết nối mới vừa mở lại
                if (ReferenceEquals(_writer, writer))
                    _isConnected = false;
                return false;
            }
        }

        private static void StopPingTimer()
        {
            var oldTimer = _pingTimer;
            _pingTimer = null;
            try { oldTimer?.Dispose(); } catch { }
        }

        public static void Disconnect()
        {
            Interlocked.Increment(ref _connectGeneration);
            _isConnected = false;
            StopPingTimer();

            var oldReader = _reader;
            var oldWriter = _writer;
            var oldClient = _client;
            _reader = null;
            _writer = null;
            _client = null;

            try { oldReader?.Dispose(); } catch { }
            try { oldWriter?.Dispose(); } catch { }
            try { oldClient?.Close(); } catch { }
        }
    }
}
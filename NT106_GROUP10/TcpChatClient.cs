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
        private static TcpClient _client;
        private static StreamReader _reader;
        private static StreamWriter _writer;
        private static readonly object _sendLock = new object();
        private static Thread _listenThread;
        private static bool _isConnected;

        // Sự kiện để ChatBoxControl / Form lắng nghe real-time
        public static event Action<SocketPacket> OnPacketReceived;

        public static bool IsConnected => _isConnected && _client != null && _client.Connected;

        public static async Task<bool> ConnectAsync(string userId, string serverIp = "127.0.0.1", int port = 8888)
        {
            Disconnect();
            try
            {
                _client = new TcpClient();
                await _client.ConnectAsync(serverIp, port);

                NetworkStream stream = _client.GetStream();
                _reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };
                _isConnected = true;

                // Đăng ký user_id với Server
                SendPacket(new SocketPacket
                {
                    Type = "REGISTER",
                    SenderId = userId
                });

                _listenThread = new Thread(ListenLoop) { IsBackground = true };
                _listenThread.Start();
                return true;
            }
            catch
            {
                _isConnected = false;
                return false;
            }
        }

        private static void ListenLoop()
        {
            try
            {
                string line;
                while (_isConnected && (line = _reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;
                    var packet = JsonConvert.DeserializeObject<SocketPacket>(line);
                    if (packet != null)
                    {
                        OnPacketReceived?.Invoke(packet);
                    }
                }
            }
            catch
            {
                // Mất kết nối tới Server
            }
            finally
            {
                _isConnected = false;
            }
        }

        public static void SendPacket(SocketPacket packet)
        {
            if (!IsConnected || _writer == null) return;
            try
            {
                string json = JsonConvert.SerializeObject(packet);
                lock (_sendLock)
                {
                    _writer.WriteLine(json);
                }
            }
            catch
            {
                _isConnected = false;
            }
        }

        public static void Disconnect()
        {
            _isConnected = false;
            try { _reader?.Dispose(); } catch { }
            try { _writer?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            _client = null;
        }
    }
}
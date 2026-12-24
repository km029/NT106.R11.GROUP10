using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

namespace NT106_GROUP10_Server
{
    public class SocketPacket
    {
        [JsonProperty("type")]
        public string Type { get; set; } // REGISTER, CHAT_MSG, SEEN, RECALL, WATCH_SYNC, CALL_...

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
        public string Extra { get; set; } // Dùng sau cho Xem cùng nhau / Call signaling
    }

    class Program
    {
        private const int DefaultPort = 8888;
        private static readonly UTF8Encoding Utf8NoBom = new UTF8Encoding(false);
        private static readonly object ClientsLock = new object();
        private static readonly Dictionary<string, StreamWriter> OnlineClients = new Dictionary<string, StreamWriter>();

        static void Main(string[] args)
        {
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }

            int port = int.TryParse(Environment.GetEnvironmentVariable("PORT"), out int envPort) && envPort > 0 && envPort <= 65535
                ? envPort
                : DefaultPort;

            TcpListener listener = new TcpListener(IPAddress.Any, port);
            listener.Start();
            Console.WriteLine($"[SERVER] TCP Server đang lắng nghe tại cổng {port}...");

            while (true)
            {
                TcpClient client = listener.AcceptTcpClient();
                Thread clientThread = new Thread(() => HandleClient(client))
                {
                    IsBackground = true
                };
                clientThread.Start();
            }
        }

        private static void HandleClient(TcpClient client)
        {
            string currentUserId = null;
            StreamReader reader = null;
            StreamWriter writer = null;

            try
            {
                client.NoDelay = true;
                NetworkStream stream = client.GetStream();
                reader = new StreamReader(stream, Utf8NoBom);
                writer = new StreamWriter(stream, Utf8NoBom) { AutoFlush = true };

                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    SocketPacket packet = JsonConvert.DeserializeObject<SocketPacket>(line);
                    if (packet == null) continue;

                    if (packet.Type == "PING")
                    {
                        lock (writer)
                        {
                            writer.WriteLine("{\"type\":\"PONG\"}");
                        }
                        continue;
                    }

                    if (packet.Type == "REGISTER")
                    {
                        if (string.IsNullOrWhiteSpace(packet.SenderId)) continue;

                        currentUserId = packet.SenderId;
                        lock (ClientsLock)
                        {
                            OnlineClients[currentUserId] = writer;
                        }
                        Console.WriteLine($"[+] User online: {currentUserId} (Tổng online: {OnlineClients.Count})");
                        continue;
                    }

                    // Các loại gói 1-1: CHAT_MSG, SEEN, RECALL, WATCH_SYNC, CALL_...
                    if (!string.IsNullOrWhiteSpace(packet.ReceiverId))
                    {
                        SendToUser(packet.ReceiverId, line);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[!] Lỗi client {currentUserId}: {ex.Message}");
            }
            finally
            {
                if (!string.IsNullOrWhiteSpace(currentUserId))
                {
                    lock (ClientsLock)
                    {
                        if (OnlineClients.TryGetValue(currentUserId, out var savedWriter) && savedWriter == writer)
                        {
                            OnlineClients.Remove(currentUserId);
                        }
                    }
                    Console.WriteLine($"[-] User offline: {currentUserId} (Tổng online: {OnlineClients.Count})");
                }

                try { reader?.Dispose(); } catch { }
                try { writer?.Dispose(); } catch { }
                try { client?.Close(); } catch { }
            }
        }

        private static void SendToUser(string receiverId, string rawJson)
        {
            StreamWriter targetWriter = null;
            lock (ClientsLock)
            {
                OnlineClients.TryGetValue(receiverId, out targetWriter);
            }

            if (targetWriter != null)
            {
                try
                {
                    lock (targetWriter)
                    {
                        targetWriter.WriteLine(rawJson);
                    }
                }
                catch
                {
                    // Client đích vừa ngắt kết nối đột ngột
                }
            }
        }
    }
}
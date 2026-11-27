using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_ChatApp
{
    public class ConnectedClientInfo
    {
        public string Id { get; init; } = Guid.NewGuid().ToString("N")[..6];
        public string Username { get; set; } = "Bilinmeyen";
        public string Endpoint { get; init; } = string.Empty;
        public DateTime ConnectedAt { get; init; } = DateTime.Now;
        public TcpClient Client { get; init; } = null!;
        public StreamWriter Writer { get; init; } = null!;

        public override string ToString() => $"{Username} ({Endpoint}) - {ConnectedAt:HH:mm:ss}";
    }

    public class ChatServer
    {
        private TcpListener? _listener;
        private CancellationTokenSource? _cts;
        private readonly object _lock = new();
        private readonly List<ConnectedClientInfo> _clients = new();

        public bool IsRunning { get; private set; }

        public event Action<string>? LogMessage;
        public event Action<List<ConnectedClientInfo>>? ClientsChanged;

        public async Task StartAsync(int port)
        {
            if (IsRunning) return;

            _cts = new CancellationTokenSource();
            _listener = new TcpListener(IPAddress.Any, port);
            _listener.Start();
            IsRunning = true;

            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Sunucu {port} portunda başlatıldı.");

            try
            {
                while (!_cts.Token.IsCancellationRequested)
                {
                    TcpClient tcpClient = await _listener.AcceptTcpClientAsync(_cts.Token);
                    _ = HandleClientAsync(tcpClient, _cts.Token);
                }
            }
            catch (OperationCanceledException)
            {
                // Sunucu durdurulurken beklenen durum
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Dinleme hatası: {ex.Message}");
            }
            finally
            {
                IsRunning = false;
            }
        }

        private async Task HandleClientAsync(TcpClient tcpClient, CancellationToken token)
        {
            string endpoint = tcpClient.Client.RemoteEndPoint?.ToString() ?? "Bilinmeyen Adres";
            ConnectedClientInfo? session = null;

            try
            {
                using NetworkStream stream = tcpClient.GetStream();
                using var reader = new StreamReader(stream, Encoding.UTF8);
                var writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                string? firstLine = await reader.ReadLineAsync(token);
                string username = string.IsNullOrWhiteSpace(firstLine) ? "Misafir" : firstLine.Trim();

                // İstemci "JOIN|username" veya doğrudan kullanıcı adı gönderebilir
                if (firstLine != null && firstLine.StartsWith("JOIN|", StringComparison.OrdinalIgnoreCase))
                {
                    string parsed = firstLine[5..].Trim();
                    if (!string.IsNullOrWhiteSpace(parsed)) username = parsed;
                }

                session = new ConnectedClientInfo
                {
                    Username = username,
                    Endpoint = endpoint,
                    Client = tcpClient,
                    Writer = writer
                };

                lock (_lock)
                {
                    _clients.Add(session);
                }

                NotifyClientsChanged();
                var joinMsg = new ChatMessage(username, "katıldı", ChatMessageType.Join);
                LogMessage?.Invoke(joinMsg.ToString());
                await BroadcastAsync(joinMsg.ToWireFormat());

                while (!token.IsCancellationRequested)
                {
                    string? line = await reader.ReadLineAsync(token);
                    if (line == null) break; // İstemci bağlantıyı kapattı

                    var chatMsg = new ChatMessage(session.Username, line, ChatMessageType.Normal);
                    LogMessage?.Invoke(chatMsg.ToString());
                    await BroadcastAsync(chatMsg.ToWireFormat());
                }
            }
            catch (OperationCanceledException)
            {
                // Kapatma sırasında normal
            }
            catch (Exception ex)
            {
                LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] İstemci hatası ({endpoint}): {ex.Message}");
            }
            finally
            {
                if (session != null)
                {
                    lock (_lock)
                    {
                        _clients.Remove(session);
                    }
                    NotifyClientsChanged();

                    var leaveMsg = new ChatMessage(session.Username, "ayrıldı", ChatMessageType.Leave);
                    LogMessage?.Invoke(leaveMsg.ToString());
                    await BroadcastAsync(leaveMsg.ToWireFormat());
                }

                tcpClient.Dispose();
            }
        }

        public async Task BroadcastAsync(string wireLine)
        {
            List<ConnectedClientInfo> snapshot;
            lock (_lock)
            {
                snapshot = _clients.ToList();
            }

            foreach (var client in snapshot)
            {
                try
                {
                    await client.Writer.WriteLineAsync(wireLine);
                }
                catch
                {
                    // Yazma hatası alan istemci kendi döngüsünde temizlenir
                }
            }
        }

        public void Stop()
        {
            _cts?.Cancel();
            _listener?.Stop();

            lock (_lock)
            {
                foreach (var c in _clients)
                {
                    try { c.Client.Close(); } catch { }
                }
                _clients.Clear();
            }

            IsRunning = false;
            NotifyClientsChanged();
            LogMessage?.Invoke($"[{DateTime.Now:HH:mm:ss}] Sunucu durduruldu.");
        }

        private void NotifyClientsChanged()
        {
            List<ConnectedClientInfo> snapshot;
            lock (_lock)
            {
                snapshot = _clients.ToList();
            }
            ClientsChanged?.Invoke(snapshot);
        }
    }
}
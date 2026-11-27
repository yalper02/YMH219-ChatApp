using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace YMH219_ChatApp
{
    public class ChatClient
    {
        private TcpClient? _client;
        private StreamWriter? _writer;
        private CancellationTokenSource? _cts;

        public bool IsConnected => _client?.Connected == true;

        public event Action<ChatMessage>? MessageReceived;
        public event Action<bool, string>? ConnectionStatusChanged;

        public async Task ConnectAsync(string host, int port, string username)
        {
            if (IsConnected) return;

            try
            {
                _cts = new CancellationTokenSource();
                _client = new TcpClient();
                await _client.ConnectAsync(host, port, _cts.Token);

                NetworkStream stream = _client.GetStream();
                var reader = new StreamReader(stream, Encoding.UTF8);
                _writer = new StreamWriter(stream, Encoding.UTF8) { AutoFlush = true };

                string safeUser = string.IsNullOrWhiteSpace(username) ? "Misafir" : username.Trim();
                await _writer.WriteLineAsync($"JOIN|{safeUser}");

                ConnectionStatusChanged?.Invoke(true, $"Bağlandı ({host}:{port})");
                _ = ListenLoopAsync(reader, _cts.Token);
            }
            catch (Exception ex)
            {
                Cleanup();
                ConnectionStatusChanged?.Invoke(false, $"Bağlantı hatası: {ex.Message}");
            }
        }

        private async Task ListenLoopAsync(StreamReader reader, CancellationToken token)
        {
            try
            {
                while (!token.IsCancellationRequested)
                {
                    string? line = await reader.ReadLineAsync(token);
                    if (line == null)
                    {
                        ConnectionStatusChanged?.Invoke(false, "Sunucu bağlantıyı kapattı.");
                        break;
                    }

                    ChatMessage msg = ChatMessage.FromWireFormat(line);
                    MessageReceived?.Invoke(msg);
                }
            }
            catch (OperationCanceledException)
            {
                // İstemci bilinçli olarak bağlantıyı kesti
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke(false, $"Bağlantı koptu: {ex.Message}");
            }
            finally
            {
                Cleanup();
            }
        }

        public async Task SendMessageAsync(string text)
        {
            if (!IsConnected || _writer == null || string.IsNullOrWhiteSpace(text))
                return;

            try
            {
                await _writer.WriteLineAsync(text.Trim());
            }
            catch (Exception ex)
            {
                ConnectionStatusChanged?.Invoke(false, $"Mesaj gönderilemedi: {ex.Message}");
                Cleanup();
            }
        }

        public void Disconnect()
        {
            _cts?.Cancel();
            Cleanup();
            ConnectionStatusChanged?.Invoke(false, "Bağlantı kesildi.");
        }

        private void Cleanup()
        {
            try { _writer?.Dispose(); } catch { }
            try { _client?.Close(); } catch { }
            _writer = null;
            _client = null;
        }
    }
}
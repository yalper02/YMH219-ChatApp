using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace YMH219_ChatApp
{
    public partial class Form1 : Form
    {
        private readonly ChatClient _chatClient = new ChatClient();
        private readonly ChatServer _chatServer = new ChatServer();

        public Form1()
        {
            InitializeComponent();

            _chatClient.MessageReceived += OnMessageReceived;
            _chatClient.ConnectionStatusChanged += OnConnectionStatusChanged;

            _chatServer.ClientsChanged += OnClientsChanged;
            _chatServer.LogMessage += OnServerLogMessage;

            btnStopServer.Enabled = false;
            SetConnectedUiState(false);
        }

        private void SafeUiUpdate(Action action)
        {
            if (IsDisposed) return;
            if (InvokeRequired)
                Invoke(action);
            else
                action();
        }

        private void OnMessageReceived(ChatMessage message)
        {
            SafeUiUpdate(() =>
            {
                lstChat.Items.Add(message.ToString());
                lstChat.TopIndex = lstChat.Items.Count - 1;
            });
        }

        private void OnConnectionStatusChanged(bool isConnected, string statusText)
        {
            SafeUiUpdate(() =>
            {
                lblStatus.Text = statusText;
                SetConnectedUiState(isConnected);

                if (!isConnected && statusText.Contains("hatasý", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(statusText, "Baðlantý Uyarýsý", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            });
        }

        private void OnClientsChanged(List<ConnectedClientInfo> clients)
        {
            SafeUiUpdate(() =>
            {
                lstClients.Items.Clear();
                foreach (var client in clients)
                {
                    lstClients.Items.Add(client.ToString());
                }
            });
        }

        private void OnServerLogMessage(string log)
        {
            SafeUiUpdate(() =>
            {
                lstChat.TopIndex = lstChat.Items.Count - 1;
            });
        }

        private void SetConnectedUiState(bool isConnected)
        {
            btnConnect.Enabled = !isConnected;
            btnDisconnect.Enabled = isConnected;
            btnSend.Enabled = isConnected;
            txtHost.Enabled = !isConnected;
            txtPort.Enabled = !isConnected;
            txtUsername.Enabled = !isConnected;
        }

        private async void btnStartServer_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                lblStatus.Text = "Geçerli bir port numarasý girin (örn. 5000).";
                return;
            }

            btnStartServer.Enabled = false;
            btnStopServer.Enabled = true;
            await _chatServer.StartAsync(port);
        }

        private void btnStopServer_Click(object sender, EventArgs e)
        {
            _chatServer.Stop();
            btnStartServer.Enabled = true;
            btnStopServer.Enabled = false;
        }

        private async void btnConnect_Click(object sender, EventArgs e)
        {
            string host = string.IsNullOrWhiteSpace(txtHost.Text) ? "127.0.0.1" : txtHost.Text.Trim();
            if (!int.TryParse(txtPort.Text.Trim(), out int port) || port < 1 || port > 65535)
            {
                lblStatus.Text = "Geçerli bir port numarasý girin (örn. 5000).";
                return;
            }

            lblStatus.Text = "Baðlanýyor...";
            btnConnect.Enabled = false;

            await _chatClient.ConnectAsync(host, port, txtUsername.Text);
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMessage.Text))
                return;

            await _chatClient.SendMessageAsync(txtMessage.Text);
            txtMessage.Clear();
            txtMessage.Focus();
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            _chatClient.Disconnect();
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            lstChat.Items.Clear();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _chatClient.Disconnect();
            _chatServer.Stop();
            base.OnFormClosing(e);
        }
        private void btnOpenServer_Click(object sender, EventArgs e)
        {
        }
    }
}
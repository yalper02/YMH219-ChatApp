namespace YMH219_ChatApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lstChat = new ListBox();
            txtUsername = new TextBox();
            txtMessage = new TextBox();
            btnSend = new Button();
            btnClear = new Button();
            txtHost = new TextBox();
            txtPort = new TextBox();
            btnConnect = new Button();
            btnDisconnect = new Button();
            lblStatus = new Label();
            btnOpenServer = new Button();
            btnStartServer = new Button();
            btnStopServer = new Button();
            lstClients = new ListBox();
            SuspendLayout();
            // 
            // lstChat
            // 
            lstChat.FormattingEnabled = true;
            lstChat.Location = new Point(32, 28);
            lstChat.Name = "lstChat";
            lstChat.Size = new Size(453, 204);
            lstChat.TabIndex = 0;
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(661, 28);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(127, 27);
            txtUsername.TabIndex = 1;
            txtUsername.Text = "Alper";
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(32, 260);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.Size = new Size(453, 164);
            txtMessage.TabIndex = 2;
            // 
            // btnSend
            // 
            btnSend.Location = new Point(498, 395);
            btnSend.Name = "btnSend";
            btnSend.Size = new Size(144, 29);
            btnSend.TabIndex = 3;
            btnSend.Text = "Gönder";
            btnSend.UseVisualStyleBackColor = true;
            btnSend.Click += btnSend_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(661, 395);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 29);
            btnClear.TabIndex = 4;
            btnClear.Text = "Temizle";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // txtHost
            // 
            txtHost.Location = new Point(661, 71);
            txtHost.Name = "txtHost";
            txtHost.Size = new Size(125, 27);
            txtHost.TabIndex = 5;
            txtHost.Text = "127.0.0.1";
            // 
            // txtPort
            // 
            txtPort.Location = new Point(661, 113);
            txtPort.Name = "txtPort";
            txtPort.Size = new Size(125, 27);
            txtPort.TabIndex = 6;
            txtPort.Text = "5000";
            // 
            // btnConnect
            // 
            btnConnect.Location = new Point(498, 71);
            btnConnect.Name = "btnConnect";
            btnConnect.Size = new Size(144, 29);
            btnConnect.TabIndex = 7;
            btnConnect.Text = "Bağlan";
            btnConnect.UseVisualStyleBackColor = true;
            btnConnect.Click += btnConnect_Click;
            // 
            // btnDisconnect
            // 
            btnDisconnect.Location = new Point(498, 113);
            btnDisconnect.Name = "btnDisconnect";
            btnDisconnect.Size = new Size(144, 29);
            btnDisconnect.TabIndex = 8;
            btnDisconnect.Text = "Bağlantıyı Kes";
            btnDisconnect.UseVisualStyleBackColor = true;
            btnDisconnect.Click += btnDisconnect_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(673, 169);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(83, 20);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Bağlı Değil";
            // 
            // btnOpenServer
            // 
            btnOpenServer.Location = new Point(498, 27);
            btnOpenServer.Name = "btnOpenServer";
            btnOpenServer.Size = new Size(144, 28);
            btnOpenServer.TabIndex = 10;
            btnOpenServer.Text = "Sunucu Penceresi";
            btnOpenServer.UseVisualStyleBackColor = true;
            btnOpenServer.Click += btnOpenServer_Click;
            // 
            // btnStartServer
            // 
            btnStartServer.Location = new Point(498, 160);
            btnStartServer.Name = "btnStartServer";
            btnStartServer.Size = new Size(144, 29);
            btnStartServer.TabIndex = 11;
            btnStartServer.Text = "Sunucu Başlat";
            btnStartServer.UseVisualStyleBackColor = true;
            btnStartServer.Click += btnStartServer_Click;
            // 
            // btnStopServer
            // 
            btnStopServer.Location = new Point(498, 203);
            btnStopServer.Name = "btnStopServer";
            btnStopServer.Size = new Size(144, 29);
            btnStopServer.TabIndex = 12;
            btnStopServer.Text = "Sunucu Durdur";
            btnStopServer.UseVisualStyleBackColor = true;
            btnStopServer.Click += btnStopServer_Click;
            // 
            // lstClients
            // 
            lstClients.FormattingEnabled = true;
            lstClients.Location = new Point(498, 265);
            lstClients.Name = "lstClients";
            lstClients.Size = new Size(288, 104);
            lstClients.TabIndex = 13;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstClients);
            Controls.Add(btnStopServer);
            Controls.Add(btnStartServer);
            Controls.Add(btnOpenServer);
            Controls.Add(lblStatus);
            Controls.Add(btnDisconnect);
            Controls.Add(btnConnect);
            Controls.Add(txtPort);
            Controls.Add(txtHost);
            Controls.Add(btnClear);
            Controls.Add(btnSend);
            Controls.Add(txtMessage);
            Controls.Add(txtUsername);
            Controls.Add(lstChat);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstChat;
        private TextBox txtUsername;
        private TextBox txtMessage;
        private Button btnSend;
        private Button btnClear;
        private TextBox txtHost;
        private TextBox txtPort;
        private Button btnConnect;
        private Button btnDisconnect;
        private Label lblStatus;
        private Button btnOpenServer;
        private Button btnStartServer;
        private Button btnStopServer;
        private ListBox lstClients;
    }
}

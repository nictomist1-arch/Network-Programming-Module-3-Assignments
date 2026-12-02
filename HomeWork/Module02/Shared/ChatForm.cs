using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace SocketChat
{
    public partial class ChatForm : Form
    {
        private readonly bool server;
        private PeerChat chat;
        private bool closing;

        public ChatForm() : this(false)
        {
        }

        public ChatForm(bool server)
        {
            InitializeComponent();
            this.server = server;
            Text = server ? "Чат TCP — сервер" : "Чат TCP — клиент";
            connectButton.Text = server ? "Ждать клиента" : "Подсоединиться";
            automaticBox.Text = server ? "Сервер отвечает сам" : "Клиент отвечает сам";
        }

        private async void connectButton_Click(object sender, EventArgs e)
        {
            string ip = ipText.Text.Trim();
            int port = (int)portBox.Value;
            bool automatic = automaticBox.Checked;
            var peer = new PeerChat();
            chat = peer;
            connectButton.Enabled = automaticBox.Enabled = false;
            ipText.Enabled = portBox.Enabled = false;

            try
            {
                if (server)
                {
                    AddLine("Ожидание клиента...");
                    await peer.AcceptAsync(ip, port);
                }
                else
                {
                    await peer.ConnectAsync(ip, port);
                }

                if (closing) return;
                AddLine("Соединение установлено");
                sendButton.Enabled = !automatic;
                byeButton.Enabled = true;
                await peer.ReadAsync(automatic, !server, new Progress<string>(AddLine));
                AddLine("Соединение закрыто");
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException ||
                                       ex is ArgumentException || ex is FormatException || ex is ObjectDisposedException)
            {
                if (!closing) AddLine(ex.Message);
            }
            finally
            {
                peer.Dispose();
                chat = null;
                if (!closing)
                {
                    connectButton.Enabled = automaticBox.Enabled = true;
                    ipText.Enabled = portBox.Enabled = true;
                    sendButton.Enabled = byeButton.Enabled = false;
                }
            }
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            string text = messageText.Text.Trim();
            if (text.Length == 0) return;
            Send(text);
            messageText.Clear();
        }

        private void byeButton_Click(object sender, EventArgs e)
        {
            Send("Bye");
        }

        private void Send(string text)
        {
            if (chat == null) return;
            try
            {
                chat.Send(text);
                AddLine("Я: " + text);
                if (string.Equals(text, "Bye", StringComparison.OrdinalIgnoreCase))
                    sendButton.Enabled = byeButton.Enabled = false;
            }
            catch (IOException ex)
            {
                AddLine(ex.Message);
            }
        }

        private void AddLine(string text)
        {
            if (!closing) historyText.AppendText(text + Environment.NewLine);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            closing = true;
            chat?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

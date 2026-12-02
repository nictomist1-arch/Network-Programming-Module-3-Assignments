using System;
using System.IO;
using System.Net.Sockets;
using System.Windows.Forms;

namespace RoomsChat
{
    public partial class ChatForm : Form
    {
        private ChatServer server;
        private ChatClient client;
        private bool closing;
        private bool connected;

        public ChatForm()
        {
            InitializeComponent();
            modeBox.SelectedIndex = 0;
            SetConnected(false);
            targetText.Enabled = false;
        }

        private void startButton_Click(object sender, EventArgs e)
        {
            try
            {
                string file = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "NetworkHomework", "RoomsChat", "accounts.json");
                server = new ChatServer(file, new Progress<string>(text =>
                {
                    if (!closing) adminLog.AppendText(text + Environment.NewLine);
                }));
                server.SetForbiddenWords(wordsText.Text);
                server.Start(serverIp.Text.Trim(), (int)serverPort.Value);
                startButton.Enabled = false;
                serverIp.Enabled = serverPort.Enabled = false;
                applyWordsButton.Enabled = banButton.Enabled = deleteButton.Enabled = true;
            }
            catch (Exception ex) when (ex is SocketException || ex is FormatException ||
                                       ex is IOException || ex is UnauthorizedAccessException || ex is ArgumentException)
            {
                server?.Dispose();
                server = null;
                adminLog.AppendText(ex.Message + Environment.NewLine);
            }
        }

        private void applyWordsButton_Click(object sender, EventArgs e)
        {
            server.SetForbiddenWords(wordsText.Text);
            adminLog.AppendText("Список запрещённых слов обновлён." + Environment.NewLine);
        }

        private void banButton_Click(object sender, EventArgs e)
        {
            Block((int)minutesBox.Value);
        }

        private void deleteButton_Click(object sender, EventArgs e)
        {
            string login = banLogin.Text.Trim();
            if (login.Length == 0) return;
            if (MessageBox.Show("Удалить " + login + " навсегда?", "Удаление пользователя",
                MessageBoxButtons.YesNo) == DialogResult.Yes)
                Block(null);
        }

        private void Block(int? minutes)
        {
            try
            {
                if (!server.Block(banLogin.Text.Trim(), minutes))
                    adminLog.AppendText("Не удалось найти или заблокировать пользователя." + Environment.NewLine);
            }
            catch (IOException ex)
            {
                adminLog.AppendText(ex.Message + Environment.NewLine);
            }
            catch (UnauthorizedAccessException ex)
            {
                adminLog.AppendText(ex.Message + Environment.NewLine);
            }
        }

        private void loginButton_Click(object sender, EventArgs e)
        {
            JoinChat(false);
        }

        private void registerButton_Click(object sender, EventArgs e)
        {
            JoinChat(true);
        }

        private async void JoinChat(bool register)
        {
            loginButton.Enabled = registerButton.Enabled = false;
            loginText.Enabled = passwordText.Enabled = clientIp.Enabled = clientPort.Enabled = false;
            var connection = new ChatClient();
            client = connection;

            try
            {
                string status = await connection.ConnectAsync(clientIp.Text.Trim(), (int)clientPort.Value,
                    loginText.Text.Trim(), passwordText.Text, register);
                if (closing) return;
                if (status != "OK")
                {
                    AddLine(status);
                    return;
                }
                AddLine("В чате: " + loginText.Text.Trim());
                SetConnected(true);
                await connection.ReceiveAsync(new Progress<string>(ReadMessage));
                AddLine("Соединение закрыто.");
            }
            catch (Exception ex) when (ex is SocketException || ex is IOException ||
                                       ex is ArgumentException || ex is ObjectDisposedException)
            {
                if (!closing) AddLine(ex.Message);
            }
            finally
            {
                connection.Dispose();
                client = null;
                if (!closing) SetConnected(false);
            }
        }

        private void SetConnected(bool value)
        {
            connected = value;
            disconnectButton.Enabled = sendButton.Enabled = value;
            createButton.Enabled = joinButton.Enabled = leaveButton.Enabled = listButton.Enabled = value;
            loginButton.Enabled = registerButton.Enabled = !value;
            loginText.Enabled = passwordText.Enabled = clientIp.Enabled = clientPort.Enabled = !value;
            if (!value) currentRoom.Text = "Вне комнаты";
        }

        private void ReadMessage(string line)
        {
            if (closing) return;
            if (line.StartsWith("ROOM\t", StringComparison.Ordinal))
            {
                string room = line.Substring(5);
                currentRoom.Text = room.Length == 0 ? "Вне комнаты" : "Комната: " + room;
                modeBox.SelectedIndex = room.Length == 0 ? 0 : 2;
            }
            else
            {
                AddLine(line);
            }
        }

        private void modeBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            targetText.Enabled = modeBox.SelectedIndex == 1;
        }

        private void sendButton_Click(object sender, EventArgs e)
        {
            string message = messageText.Text.Trim();
            if (message.Length == 0) return;
            if (modeBox.SelectedIndex == 1)
                Send("PRIVATE", targetText.Text.Trim(), message);
            else if (modeBox.SelectedIndex == 2)
                Send("ROOM", "", message);
            else
                Send("ALL", "", message);
            messageText.Clear();
        }

        private void createButton_Click(object sender, EventArgs e) { Send("CREATE", roomText.Text.Trim()); }
        private void joinButton_Click(object sender, EventArgs e) { Send("JOIN", roomText.Text.Trim()); }
        private void leaveButton_Click(object sender, EventArgs e) { Send("LEAVE"); }
        private void listButton_Click(object sender, EventArgs e) { Send("LIST"); }

        private void disconnectButton_Click(object sender, EventArgs e)
        {
            Send("BYE");
            disconnectButton.Enabled = sendButton.Enabled = false;
            createButton.Enabled = joinButton.Enabled = leaveButton.Enabled = listButton.Enabled = false;
        }

        private void Send(string command, params string[] arguments)
        {
            if (!connected) return;
            try
            {
                client.Send(command, arguments);
            }
            catch (IOException ex)
            {
                AddLine(ex.Message);
                client.Dispose();
            }
            catch (ObjectDisposedException) { }
        }

        private void AddLine(string text)
        {
            if (!closing) historyText.AppendText(text + Environment.NewLine);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            closing = true;
            client?.Dispose();
            server?.Dispose();
            base.OnFormClosing(e);
        }
    }
}

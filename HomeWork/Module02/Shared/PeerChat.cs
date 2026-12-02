using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SocketChat
{
    internal sealed class PeerChat : IDisposable
    {
        private readonly object sendLock = new object();
        private TcpListener listener;
        private TcpClient client;
        private StreamWriter writer;
        private bool sentBye;

        public async Task ConnectAsync(string ip, int port)
        {
            client = new TcpClient();
            await client.ConnectAsync(ip, port).ConfigureAwait(false);
            PrepareWriter();
        }

        public async Task AcceptAsync(string ip, int port)
        {
            var waiting = new TcpListener(IPAddress.Parse(ip), port);
            listener = waiting;
            waiting.Start();
            try
            {
                client = await waiting.AcceptTcpClientAsync().ConfigureAwait(false);
                PrepareWriter();
            }
            finally
            {
                waiting.Stop();
                listener = null;
            }
        }

        private void PrepareWriter()
        {
            client.SendTimeout = 2000;
            writer = new StreamWriter(client.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };
        }

        public void Send(string message)
        {
            lock (sendLock)
            {
                if (sentBye) return;
                writer.WriteLine(message);
                sentBye = string.Equals(message, "Bye", StringComparison.OrdinalIgnoreCase);
            }
        }

        public async Task ReadAsync(bool automatic, bool initiator, IProgress<string> messages)
        {
            string[] phrases = { "Привет!", "Как дела?", "Что нового?", "У меня всё хорошо.", "Рад пообщаться!" };
            Random random = new Random();
            int replies = 0;
            if (automatic && initiator)
            {
                Send("Привет!");
                messages.Report("Я: Привет!");
            }

            using (var reader = new StreamReader(client.GetStream(), Encoding.UTF8))
            {
                string message;
                while ((message = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
                {
                    messages.Report("Собеседник: " + message);
                    if (string.Equals(message, "Bye", StringComparison.OrdinalIgnoreCase)) break;

                    if (automatic)
                    {
                        await Task.Delay(350).ConfigureAwait(false);
                        string reply = ++replies <= 5 ? phrases[random.Next(phrases.Length)] : "Bye";
                        Send(reply);
                        messages.Report("Я: " + reply);
                        if (reply == "Bye") break;
                    }
                }
            }
        }

        public void Dispose()
        {
            listener?.Stop();
            client?.Close();
        }
    }
}

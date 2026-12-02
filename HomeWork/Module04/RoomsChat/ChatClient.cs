using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace RoomsChat
{
    internal sealed class ChatClient : IDisposable
    {
        private TcpClient connection;
        private StreamReader reader;
        private StreamWriter writer;

        public async Task<string> ConnectAsync(string ip, int port, string login, string password, bool register)
        {
            connection = new TcpClient();
            await connection.ConnectAsync(ip, port).ConfigureAwait(false);
            connection.SendTimeout = 2000;
            var stream = connection.GetStream();
            reader = new StreamReader(stream, Encoding.UTF8);
            writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            Send(register ? "REGISTER" : "LOGIN", login, password);
            return await reader.ReadLineAsync().ConfigureAwait(false) ?? "Сервер закрыл соединение.";
        }

        public void Send(string command, params string[] arguments)
        {
            foreach (string value in arguments)
                command += "\t" + value.Replace('\t', ' ').Replace('\r', ' ').Replace('\n', ' ');
            writer.WriteLine(command);
        }

        public async Task ReceiveAsync(IProgress<string> messages)
        {
            string line;
            while ((line = await reader.ReadLineAsync().ConfigureAwait(false)) != null)
                messages.Report(line);
        }

        public void Dispose()
        {
            connection?.Close();
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace RoomsChat
{
    internal sealed class ChatServer : IDisposable
    {
        private readonly object sync = new object();
        private readonly AccountStore accounts;
        private readonly HashSet<TcpClient> connections = new HashSet<TcpClient>();
        private readonly Dictionary<string, Session> users = new Dictionary<string, Session>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, string> rooms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly IProgress<string> adminLog;
        private TcpListener listener;
        private Regex forbidden;

        public ChatServer(string accountsFile, IProgress<string> adminLog)
        {
            accounts = new AccountStore(accountsFile);
            this.adminLog = adminLog;
        }

        public void Start(string ip, int port)
        {
            var server = new TcpListener(IPAddress.Parse(ip), port);
            server.Start();
            listener = server;
            new Thread(() => AcceptClients(server)) { IsBackground = true }.Start();
            Log("Сервер запущен на " + ip + ":" + port);
        }

        private void AcceptClients(TcpListener server)
        {
            try
            {
                while (true)
                {
                    TcpClient client = server.AcceptTcpClient();
                    lock (sync)
                    {
                        if (listener != server)
                        {
                            client.Close();
                            return;
                        }
                        connections.Add(client);
                    }

                    new Thread(() => Talk(client)) { IsBackground = true }.Start();
                }
            }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
        }

        private void Talk(TcpClient client)
        {
            Session session = null;
            try
            {
                client.SendTimeout = 2000;
                using (var stream = client.GetStream())
                using (var reader = new StreamReader(stream, Encoding.UTF8))
                {
                    session = new Session(client, stream);
                    string line = reader.ReadLine();
                    if (line == null) return;
                    lock (sync)
                    {
                        if (!connections.Contains(client)) return;
                        string error = Authorize(session, line.Split('\t'));
                        if (error != null)
                        {
                            session.Send(error);
                            return;
                        }
                    }

                    while ((line = reader.ReadLine()) != null)
                    {
                        lock (sync)
                        {
                            Session current;
                            if (!users.TryGetValue(session.Login, out current) || current != session)
                                break;
                            if (line == "BYE") break;
                            OnMessage(session, line.Split(new[] { '\t' }, 3));
                        }
                    }
                }
            }
            catch (IOException) { }
            catch (SocketException) { }
            catch (ObjectDisposedException) { }
            finally
            {
                lock (sync)
                {
                    connections.Remove(client);
                    Session current;
                    if (session?.Login != null && users.TryGetValue(session.Login, out current) && current == session)
                    {
                        users.Remove(session.Login);
                        Log("Отключился: " + session.Login);
                    }
                }
                client.Close();
            }
        }

        private string Authorize(Session session, string[] data)
        {
            if (data.Length != 3 || (data[0] != "LOGIN" && data[0] != "REGISTER") || !ValidName(data[1]))
                return "Укажите логин до 24 символов. Допустимы буквы, цифры, дефис и подчёркивание.";

            string name = data[1];
            string password = data[2];
            ChatAccount account = accounts.Find(name);
            if (account != null && account.Deleted) return "Этот пользователь удалён навсегда.";
            if (account != null && account.BannedUntil > DateTime.UtcNow)
            {
                return "Пользователь заблокирован до " + account.BannedUntil.ToLocalTime().ToString("dd.MM.yyyy HH:mm:ss");
            }

            if (data[0] == "REGISTER")
            {
                if (account?.PasswordHash != null || users.ContainsKey(name)) return "Логин уже занят.";
                if (password.Length < 4 || password.Length > 80) return "Введите пароль от 4 до 80 символов.";
                try
                {
                    accounts.Register(name, password);
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    Log("Ошибка сохранения учётной записи: " + ex.Message);
                    return "Не удалось сохранить учётную запись.";
                }
            }
            else if (account?.PasswordHash != null)
            {
                if (password.Length > 80 || !accounts.PasswordMatches(account, password)) return "Неверный пароль.";
            }
            else if (password.Length != 0)
            {
                return "Логин не зарегистрирован. Зарегистрируйтесь или войдите без пароля.";
            }

            if (users.ContainsKey(name)) return "Этот пользователь уже в чате.";
            session.Login = account?.Login ?? name;
            users.Add(session.Login, session);
            session.Send("OK");
            Log("Вошёл: " + session.Login);
            return null;
        }

        private void OnMessage(Session from, string[] fields)
        {
            string target = fields.Length > 1 ? fields[1].Trim() : "";
            string message = fields.Length > 2 ? fields[2].Trim() : "";
            switch (fields[0])
            {
                case "ALL":
                    if (message.Length == 0) break;
                    string general = "[Общий] " + from.Login + ": " + Censor(from, message);
                    foreach (Session user in users.Values) user.Send(general);
                    break;
                case "PRIVATE":
                    if (message.Length == 0) break;
                    Session recipient;
                    if (!users.TryGetValue(target, out recipient) || recipient == from)
                    {
                        from.Send("Укажи другого пользователя, который сейчас в чате.");
                        break;
                    }
                    string personal = "[Личное " + from.Login + " → " + recipient.Login + "] " + Censor(from, message);
                    recipient.Send(personal);
                    from.Send(personal);
                    break;
                case "ROOM":
                    if (message.Length == 0) break;
                    if (from.Room == null)
                    {
                        from.Send("Сначала войди в комнату.");
                        break;
                    }
                    string roomMessage = "[" + from.Room + "] " + from.Login + ": " + Censor(from, message);
                    foreach (Session user in users.Values)
                        if (user.Room == from.Room) user.Send(roomMessage);
                    break;
                case "CREATE":
                    if (!ValidName(target)) { from.Send("Неверное имя комнаты."); break; }
                    if (rooms.ContainsKey(target)) { from.Send("Комната уже существует. Нажми «Войти»."); break; }
                    rooms.Add(target, target);
                    from.Room = target;
                    from.Send("ROOM\t" + from.Room);
                    break;
                case "JOIN":
                    string room;
                    if (!rooms.TryGetValue(target, out room)) { from.Send("Комната не найдена."); break; }
                    from.Room = room;
                    from.Send("ROOM\t" + from.Room);
                    break;
                case "LEAVE":
                    from.Room = null;
                    from.Send("ROOM\t");
                    break;
                case "LIST":
                    from.Send("В чате: " + string.Join(", ", users.Keys));
                    from.Send(rooms.Count == 0 ? "Комнат пока нет." : "Комнаты: " + string.Join(", ", rooms.Keys));
                    break;
            }
        }

        private static bool ValidName(string text)
        {
            return Regex.IsMatch(text, @"\A[\p{L}\p{N}_-]{1,24}\z");
        }

        public void SetForbiddenWords(string words)
        {
            var list = words.Split(new[] { ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(word => word.Trim()).Where(word => word.Length > 0).Select(Regex.Escape).ToArray();
            lock (sync)
            {
                forbidden = list.Length == 0 ? null : new Regex(
                    @"(?<![\p{L}\p{N}_])(?:" + string.Join("|", list) + @")(?![\p{L}\p{N}_])",
                    RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
            }
        }

        private string Censor(Session from, string message)
        {
            if (forbidden == null || !forbidden.IsMatch(message)) return message;
            Log("Цензура: запрещённое слово отправил " + from.Login);
            return forbidden.Replace(message, "###");
        }

        public bool Block(string login, int? minutes)
        {
            if (!ValidName(login)) return false;
            lock (sync)
            {
                Session active;
                users.TryGetValue(login, out active);
                if (active == null && accounts.Find(login) == null) return false;
                string canonicalName = active?.Login ?? login;
                if (!accounts.Block(canonicalName, minutes)) return false;

                if (active != null)
                {
                    users.Remove(login);
                    active.Send(minutes.HasValue ? "Вы заблокированы на " + minutes + " мин." : "Вы удалены из чата навсегда.");
                    active.Client.Close();
                }
                Log(minutes.HasValue ? "Бан " + canonicalName + " на " + minutes + " мин." : "Удалён навсегда: " + canonicalName);
                return true;
            }
        }

        private void Log(string text)
        {
            adminLog?.Report(DateTime.Now.ToString("HH:mm:ss") + "  " + text);
        }

        public void Dispose()
        {
            lock (sync)
            {
                listener?.Stop();
                listener = null;
                foreach (TcpClient client in connections) client.Close();
                connections.Clear();
                users.Clear();
            }
        }

        private sealed class Session
        {
            public TcpClient Client { get; }
            public string Login;
            public string Room;
            private readonly StreamWriter writer;

            public Session(TcpClient client, Stream stream)
            {
                Client = client;
                writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
            }

            public void Send(string text)
            {
                try { writer.WriteLine(text); }
                catch (IOException) { Client.Close(); }
                catch (ObjectDisposedException) { Client.Close(); }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Web.Script.Serialization;

namespace RoomsChat
{
    public sealed class ChatAccount
    {
        public string Login { get; set; }
        public string Salt { get; set; }
        public string PasswordHash { get; set; }
        public DateTime BannedUntil { get; set; }
        public bool Deleted { get; set; }

        public ChatAccount()
        {
            BannedUntil = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
        }
    }

    internal sealed class AccountStore
    {
        private readonly string file;
        private readonly JavaScriptSerializer json = new JavaScriptSerializer();
        private readonly Dictionary<string, ChatAccount> accounts =
            new Dictionary<string, ChatAccount>(StringComparer.OrdinalIgnoreCase);

        public AccountStore(string file)
        {
            this.file = file;
            if (File.Exists(file))
                foreach (ChatAccount account in json.Deserialize<List<ChatAccount>>(File.ReadAllText(file)))
                    accounts.Add(account.Login, account);
        }

        public ChatAccount Find(string login)
        {
            ChatAccount account;
            accounts.TryGetValue(login, out account);
            return account;
        }

        public void Register(string login, string password)
        {
            var account = new ChatAccount { Login = login };
            byte[] salt = new byte[16];
            using (var random = RandomNumberGenerator.Create()) random.GetBytes(salt);
            account.Salt = Convert.ToBase64String(salt);
            account.PasswordHash = Hash(password, salt);
            SaveAccount(account);
        }

        public bool PasswordMatches(ChatAccount account, string password)
        {
            return account.PasswordHash == Hash(password, Convert.FromBase64String(account.Salt));
        }

        public bool Block(string login, int? minutes)
        {
            ChatAccount existing = Find(login);
            if (existing?.Deleted == true) return false;

            var account = new ChatAccount { Login = existing?.Login ?? login };
            if (minutes.HasValue)
            {
                account.Salt = existing?.Salt;
                account.PasswordHash = existing?.PasswordHash;
                account.BannedUntil = DateTime.UtcNow.AddMinutes(minutes.Value);
            }
            else
            {
                account.Deleted = true;
            }

            SaveAccount(account);
            return true;
        }

        private static string Hash(string password, byte[] salt)
        {
            using (var hash = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
                return Convert.ToBase64String(hash.GetBytes(32));
        }

        private void SaveAccount(ChatAccount account)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            var copy = new Dictionary<string, ChatAccount>(accounts, StringComparer.OrdinalIgnoreCase);
            copy[account.Login] = account;
            string temporary = file + ".tmp";
            File.WriteAllText(temporary, json.Serialize(copy.Values));
            if (File.Exists(file)) File.Replace(temporary, file, null);
            else File.Move(temporary, file);
            accounts[account.Login] = account;
        }
    }
}

using Module05;
using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace WeatherMovies
{
    internal static class MovieService
    {
        public static async Task<Movie> FindAsync(string title, string key)
        {
            string url = "https://www.omdbapi.com/?type=movie&plot=short&t=" + Uri.EscapeDataString(title)
                + "&apikey=" + Uri.EscapeDataString(key);
            return await WebApi.GetJsonAsync<Movie>(url, "OMDb не принял ключ API.");
        }

        public static async Task SendAsync(string host, int port, bool tls, string login, string password,
            string from, string to, string subject, string body, string result)
        {
            using (var file = new MemoryStream(Encoding.UTF8.GetBytes(result)))
            using (var mail = new MailMessage(from, to, subject, body))
            using (var smtp = new SmtpClient(host, port))
            {
                mail.SubjectEncoding = Encoding.UTF8;
                mail.BodyEncoding = Encoding.UTF8;
                var attachment = new Attachment(file, "movie.txt", MediaTypeNames.Text.Plain);
                attachment.ContentType.CharSet = "utf-8";
                attachment.ContentDisposition.FileName = "movie.txt";
                mail.Attachments.Add(attachment);
                smtp.EnableSsl = tls;
                if (login.Length > 0)
                    smtp.Credentials = new NetworkCredential(login, password);

                await smtp.SendMailAsync(mail);
            }
        }

        internal sealed class Movie
        {
            public string Response { get; set; }
            public string Error { get; set; }
            public string Title { get; set; }
            public string Year { get; set; }
            public string Genre { get; set; }
            public string Director { get; set; }
            public string Actors { get; set; }
            public string Runtime { get; set; }
            public string imdbRating { get; set; }
            public string Plot { get; set; }

            public override string ToString()
            {
                return string.Join(Environment.NewLine, Title + " (" + Year + ")", "Жанр: " + Genre,
                    "Режиссёр: " + Director, "Актёры: " + Actors, "Длительность: " + Runtime,
                    "IMDb: " + imdbRating, "", Plot, "", "Источник: OMDb");
            }
        }
    }
}

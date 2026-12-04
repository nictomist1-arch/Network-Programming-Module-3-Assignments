using System;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WeatherMovies
{
    public partial class Form1 : Form
    {
        private string movieResult;

        public Form1()
        {
            InitializeComponent();
            weatherKey.Text = Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY") ?? "";
            movieKey.Text = Environment.GetEnvironmentVariable("OMDB_API_KEY") ?? "";
        }

        private async void todayButton_Click(object sender, EventArgs e)
        {
            await LoadWeatherAsync(false);
        }

        private async void weekButton_Click(object sender, EventArgs e)
        {
            await LoadWeatherAsync(true);
        }

        private async Task LoadWeatherAsync(bool week)
        {
            string city = cityText.Text.Trim();
            string key = weatherKey.Text.Trim();
            if (city == "" || key == "")
            {
                weatherInfo.Text = "Введи город и ключ OpenWeatherMap.";
                return;
            }

            todayButton.Enabled = weekButton.Enabled = false;
            weatherInfo.Text = "Загружаю погоду...";
            try
            {
                string result = await WeatherService.GetAsync(city, key, week);
                if (!IsDisposed) weatherInfo.Text = result;
            }
            catch (Exception ex)
            {
                if (!IsDisposed) weatherInfo.Text = ex.Message;
            }
            finally
            {
                if (!IsDisposed) todayButton.Enabled = weekButton.Enabled = true;
            }
        }

        private async void movieButton_Click(object sender, EventArgs e)
        {
            movieResult = null;
            sendButton.Enabled = false;
            mailStatus.Text = "Вложение: сначала найди фильм.";
            string title = movieTitle.Text.Trim();
            string key = movieKey.Text.Trim();
            if (title == "" || key == "")
            {
                movieInfo.Text = "Введи название фильма и ключ OMDb.";
                return;
            }

            movieButton.Enabled = false;
            movieInfo.Text = "Ищу фильм...";
            try
            {
                MovieService.Movie movie = await MovieService.FindAsync(title, key);
                if (IsDisposed) return;
                if (movie.Response == "True")
                {
                    movieResult = movie.ToString();
                    movieInfo.Text = movieResult;
                    mailStatus.Text = "Вложение: movie.txt (" + movie.Title + ")";
                    sendButton.Enabled = true;
                }
                else
                {
                    movieInfo.Text = movie.Error ?? "Фильм не найден.";
                }
            }
            catch (Exception ex)
            {
                if (!IsDisposed) movieInfo.Text = ex.Message;
            }
            finally
            {
                if (!IsDisposed) movieButton.Enabled = true;
            }
        }

        private async void sendButton_Click(object sender, EventArgs e)
        {
            if (movieResult == null) return;
            string host = smtpHost.Text.Trim();
            string from = fromText.Text.Trim();
            string to = toText.Text.Trim();
            string subject = subjectText.Text.Trim();
            if (host == "" || from == "" || to == "" || subject == "" || bodyText.Text.Trim() == "")
            {
                mailStatus.Text = "Заполни сервер SMTP, отправителя, адресата, тему и текст.";
                return;
            }

            movieButton.Enabled = sendButton.Enabled = false;
            mailStatus.Text = "Отправляю письмо...";
            try
            {
                await MovieService.SendAsync(host, (int)smtpPort.Value, tlsBox.Checked, loginText.Text.Trim(),
                    passwordText.Text, from, to, subject, bodyText.Text, movieResult);
                if (!IsDisposed) mailStatus.Text = "Письмо с файлом movie.txt отправлено.";
            }
            catch (Exception ex)
            {
                if (!IsDisposed) mailStatus.Text = ex.Message;
            }
            finally
            {
                if (!IsDisposed) movieButton.Enabled = sendButton.Enabled = true;
            }
        }
    }
}

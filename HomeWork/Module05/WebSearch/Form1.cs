using Module05;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WebSearch
{
    public partial class Form1 : Form
    {
        private readonly ToolTip imageTip = new ToolTip();

        public Form1()
        {
            InitializeComponent();
        }

        private async void textSearchButton_Click(object sender, EventArgs e)
        {
            string query = textQuery.Text.Trim();
            if (query == "" || (!wikiBox.Checked && !stackBox.Checked))
            {
                textStatus.Text = "Введи запрос и отметь источник.";
                return;
            }

            textSearchButton.Enabled = false;
            textDetails.Clear();
            textResults.Items.Clear();
            textStatus.Text = "Ищу...";
            var errors = new List<string>();
            var searches = new List<Task>();
            if (wikiBox.Checked)
                searches.Add(AddTextResultsAsync("Википедия", SearchService.WikipediaAsync(query), errors));
            if (stackBox.Checked)
                searches.Add(AddTextResultsAsync("Stack Overflow", SearchService.StackOverflowAsync(query), errors));

            await Task.WhenAll(searches);
            if (IsDisposed) return;
            textStatus.Text = "Результатов: " + textResults.Items.Count + ErrorSummary(errors);
            textSearchButton.Enabled = true;
        }

        private async Task AddTextResultsAsync(string source, Task<List<SearchResult>> search, List<string> errors)
        {
            try
            {
                List<SearchResult> results = await search;
                if (IsDisposed) return;
                foreach (SearchResult result in results)
                {
                    var row = new ListViewItem(source);
                    row.SubItems.Add(result.Title);
                    row.Tag = result;
                    textResults.Items.Add(row);
                }
            }
            catch (Exception ex)
            {
                errors.Add(source + " — " + ex.Message);
            }
        }

        private void textResults_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (textResults.SelectedItems.Count == 0) return;
            var result = (SearchResult)textResults.SelectedItems[0].Tag;
            textDetails.Text = result.Title + Environment.NewLine + Environment.NewLine
                + result.Description + Environment.NewLine + Environment.NewLine + result.Link;
        }

        private void textResults_DoubleClick(object sender, EventArgs e)
        {
            if (textResults.SelectedItems.Count > 0)
                OpenLink(((SearchResult)textResults.SelectedItems[0].Tag).Link);
        }

        private async void imageSearchButton_Click(object sender, EventArgs e)
        {
            string query = imageQuery.Text.Trim();
            if (query == "" || (!commonsBox.Checked && !openverseBox.Checked))
            {
                imageStatus.Text = "Введи запрос и отметь источник.";
                return;
            }

            imageSearchButton.Enabled = false;
            ClearImages();
            imageStatus.Text = "Ищу картинки...";
            var errors = new List<string>();
            var searches = new List<Task<int>>();
            if (commonsBox.Checked)
                searches.Add(AddImagesAsync("Wikimedia Commons", SearchService.CommonsAsync(query), errors));
            if (openverseBox.Checked)
                searches.Add(AddImagesAsync("Openverse", SearchService.OpenverseAsync(query), errors));

            int[] totals = await Task.WhenAll(searches);
            if (IsDisposed) return;
            imageStatus.Text = "Найдено: " + imageResults.Controls.Count + ", загружено картинок: " + totals.Sum()
                + ErrorSummary(errors);
            imageSearchButton.Enabled = true;
        }

        private async Task<int> AddImagesAsync(string source, Task<List<SearchResult>> search, List<string> errors)
        {
            try
            {
                List<SearchResult> results = await search;
                if (IsDisposed) return 0;
                var loaded = await Task.WhenAll(results.Select(result => AddImageAsync(source, result)));
                return loaded.Count(success => success);
            }
            catch (Exception ex)
            {
                errors.Add(source + " — " + ex.Message);
                return 0;
            }
        }

        private async Task<bool> AddImageAsync(string source, SearchResult result)
        {
            var card = new Panel { Width = 172, Height = 153, Margin = new Padding(6) };
            var picture = new PictureBox
            {
                Location = new Point(2, 1),
                Size = new Size(168, 110),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = SystemColors.ControlLight
            };
            var link = new LinkLabel
            {
                Location = new Point(3, 113),
                Size = new Size(165, 34),
                Text = result.Title + Environment.NewLine + source
            };
            link.LinkClicked += (_, __) => OpenLink(result.Link);
            imageTip.SetToolTip(picture, result.Title + Environment.NewLine + result.Description);
            card.Controls.Add(picture);
            card.Controls.Add(link);
            imageResults.Controls.Add(card);

            Image image = await LoadImageAsync(result.Thumbnail);
            if (image == null && result.Original != result.Thumbnail)
                image = await LoadImageAsync(result.Original);

            if (IsDisposed)
            {
                image?.Dispose();
                return false;
            }
            picture.Image = image;
            if (image == null) imageTip.SetToolTip(picture, "Предпросмотр недоступен. Открой источник под картинкой.");
            return image != null;
        }

        private static async Task<Image> LoadImageAsync(string address)
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out Uri url) || url.Scheme != Uri.UriSchemeHttps)
                return null;

            try
            {
                byte[] bytes = await WebApi.GetBytesAsync(url.AbsoluteUri);
                using (var stream = new MemoryStream(bytes))
                using (Image image = Image.FromStream(stream))
                    return new Bitmap(image);
            }
            catch (Exception)
            {
                return null;
            }
        }

        private void ClearImages()
        {
            while (imageResults.Controls.Count > 0)
            {
                Control card = imageResults.Controls[0];
                foreach (PictureBox picture in card.Controls.OfType<PictureBox>())
                    picture.Image?.Dispose();
                card.Dispose();
            }
        }

        private static string ErrorSummary(List<string> errors)
        {
            return errors.Count == 0 ? "" : Environment.NewLine + string.Join(Environment.NewLine, errors);
        }

        private static void OpenLink(string address)
        {
            if (!Uri.TryCreate(address, UriKind.Absolute, out Uri url) || url.Scheme != Uri.UriSchemeHttps)
                return;

            try
            {
                Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Не удалось открыть ссылку");
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            ClearImages();
            imageTip.Dispose();
            base.OnFormClosed(e);
        }
    }
}

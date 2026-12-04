using Module05;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace WebSearch
{
    internal sealed class SearchResult
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string Thumbnail { get; set; }
        public string Original { get; set; }
    }

    internal static class SearchService
    {
        public static async Task<List<SearchResult>> WikipediaAsync(string query)
        {
            string language = Regex.IsMatch(query, @"\p{IsCyrillic}") ? "ru" : "en";
            string host = "https://" + language + ".wikipedia.org";
            string url = host + "/w/api.php?action=query&list=search&format=json&srlimit=10&srsearch="
                + Uri.EscapeDataString(query);
            var data = await WebApi.GetJsonAsync<WikiSearch>(url);

            return data.query.search.Select(item => new SearchResult
            {
                Title = item.title,
                Description = WebUtility.HtmlDecode(Regex.Replace(item.snippet ?? "", "<[^>]*>", "")),
                Link = host + "/?curid=" + item.pageid
            }).ToList();
        }

        public static async Task<List<SearchResult>> StackOverflowAsync(string query)
        {
            string site = Regex.IsMatch(query, @"\p{IsCyrillic}") ? "ru.stackoverflow" : "stackoverflow";
            string url = "https://api.stackexchange.com/2.3/search/advanced?pagesize=10&sort=relevance&site="
                + site + "&q=" + Uri.EscapeDataString(query);
            var data = await WebApi.GetJsonAsync<StackSearch>(url);

            return data.items.Select(item => new SearchResult
            {
                Title = WebUtility.HtmlDecode(item.title),
                Description = "Ответов: " + item.answer_count,
                Link = item.link
            }).ToList();
        }

        public static async Task<List<SearchResult>> CommonsAsync(string query)
        {
            string url = "https://commons.wikimedia.org/w/api.php?action=query&format=json&formatversion=2"
                + "&generator=search&gsrnamespace=6&gsrlimit=10&prop=imageinfo&iiprop=url%7Cmime"
                + "&iiurlwidth=250&gsrsearch=" + Uri.EscapeDataString(query + " filemime:image/jpeg");
            var data = await WebApi.GetJsonAsync<CommonsSearch>(url);
            if (data.query == null) return new List<SearchResult>();

            return data.query.pages.Where(page => page.imageinfo != null && page.imageinfo.Length > 0)
                .OrderBy(page => page.index).Select(page => new SearchResult
                {
                    Title = page.title.StartsWith("File:") ? page.title.Substring(5) : page.title,
                    Thumbnail = page.imageinfo[0].thumburl,
                    Link = page.imageinfo[0].descriptionurl
                }).ToList();
        }

        public static async Task<List<SearchResult>> OpenverseAsync(string query)
        {
            string url = "https://api.openverse.org/v1/images/?page_size=10&extension=jpg&mature=false&q="
                + Uri.EscapeDataString(query);
            var data = await WebApi.GetJsonAsync<OpenverseSearch>(url);

            return data.results.Select(item => new SearchResult
            {
                Title = string.IsNullOrWhiteSpace(item.title) ? "Изображение" : WebUtility.HtmlDecode(item.title),
                Thumbnail = item.thumbnail,
                Original = item.url,
                Link = item.foreign_landing_url,
                Description = item.attribution
            }).ToList();
        }

        private sealed class WikiSearch { public WikiPage query { get; set; } }
        private sealed class WikiPage { public WikiItem[] search { get; set; } }
        private sealed class WikiItem
        {
            public string title { get; set; }
            public int pageid { get; set; }
            public string snippet { get; set; }
        }

        private sealed class StackSearch { public StackItem[] items { get; set; } }
        private sealed class StackItem
        {
            public string title { get; set; }
            public string link { get; set; }
            public int answer_count { get; set; }
        }

        private sealed class CommonsSearch { public CommonsPage query { get; set; } }
        private sealed class CommonsPage { public CommonsItem[] pages { get; set; } }
        private sealed class CommonsItem
        {
            public string title { get; set; }
            public int index { get; set; }
            public ImageInfo[] imageinfo { get; set; }
        }
        private sealed class ImageInfo
        {
            public string thumburl { get; set; }
            public string descriptionurl { get; set; }
        }

        private sealed class OpenverseSearch { public OpenverseItem[] results { get; set; } }
        private sealed class OpenverseItem
        {
            public string title { get; set; }
            public string thumbnail { get; set; }
            public string url { get; set; }
            public string foreign_landing_url { get; set; }
            public string attribution { get; set; }
        }
    }
}

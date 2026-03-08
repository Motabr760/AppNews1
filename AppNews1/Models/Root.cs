using Newtonsoft.Json;
using System.Collections.Generic;

namespace AppNews1.Models
{
    public class Root
    {
        [JsonProperty("totalArticles")]
        public int TotalArticles { get; set; }

        [JsonProperty("articles")]
        public List<Article> Articles { get; set; }
    }

    public class Article
    {
        [JsonProperty("title")]
        public string title { get; set; } = "";

        [JsonProperty("description")]
        public string description { get; set; } = "";

        [JsonProperty("content")]
        public string content { get; set; } = "";

        [JsonProperty("image")]
        public string image { get; set; } = "";

        [JsonProperty("url")]
        public string url { get; set; } = "";
    }
}
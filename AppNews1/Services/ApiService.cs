using AppNews1.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace AppNews1.Services
{
    public class ApiService
    {
        private readonly HttpClient httpClient = new HttpClient();

        public async Task<Root> GetNews(string categoryName)
        {
            var response = await httpClient.GetStringAsync(
                $"https://gnews.io/api/v4/top-headlines?category={categoryName.ToLower()}&apikey=41ab61e445ec08168e89534e2108ad65&lang=en"
            );

            return JsonConvert.DeserializeObject<Root>(response);
        }
    }
}
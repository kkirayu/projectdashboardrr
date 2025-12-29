using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json; 

namespace projectdashboard.Utils
{
    public class ApiHelper
    {
        // Ganti dengan URL Laravel Anda (misal localhost)
        private static readonly string BaseUrl = "https://api-akademik-puce.vercel.app/api/api/";

        public static async Task<T> PostAsync<T>(string endpoint, object payload)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseUrl);

                // Jika ada token, pasang di Header
                if (Session.IsLoggedIn())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", Session.Token);
                }

                var json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await client.PostAsync(endpoint, content);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    // Handle error standar
                    throw new Exception($"Error {response.StatusCode}: {responseString}");
                }

                return JsonConvert.DeserializeObject<T>(responseString);
            }
        }

        public static async Task<T> GetAsync<T>(string endpoint)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri(BaseUrl);

                if (Session.IsLoggedIn())
                {
                    client.DefaultRequestHeaders.Authorization =
                        new AuthenticationHeaderValue("Bearer", Session.Token);
                }

                var response = await client.GetAsync(endpoint);
                var responseString = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    throw new Exception($"Error {response.StatusCode}: {responseString}");
                }

                return JsonConvert.DeserializeObject<T>(responseString);
            }
        }
    }
}
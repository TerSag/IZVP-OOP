using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace GuiWithRestApi
{
    public class PostService
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        private const string ApiUrl = "https://jsonplaceholder.typicode.com/posts";

        public async Task<List<Post>> GetPostsAsync()
        {
            try
            {
                HttpResponseMessage response = await _httpClient.GetAsync(ApiUrl);
                response.EnsureSuccessStatusCode();

                string jsonResponse = await response.Content.ReadAsStringAsync();

                var posts = JsonSerializer.Deserialize<List<Post>>(jsonResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return posts ?? new List<Post>();
            }
            catch
            {
                throw;
            }
        }
    }
}
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace GuiWithRestApi
{
    public class ApiService
    {
        private static readonly HttpClient _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public const string DefaultPostsUrl = "https://jsonplaceholder.typicode.com/posts";
        public const string InvalidResourceUrl = "https://jsonplaceholder.typicode.com/invalid-resource";

        public async Task<List<Post>> GetPostsAsync(string? endpointUrl = null)
        {
            string url = string.IsNullOrWhiteSpace(endpointUrl) ? DefaultPostsUrl : endpointUrl;

            HttpResponseMessage response;
            try
            {
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead);
            }
            catch (TaskCanceledException)
            {
                throw new NetworkUnavailableException("Не вдалося підключитися до сервера (перевищено час очікування).");
            }
            catch (HttpRequestException)
            {
                throw new NetworkUnavailableException("Не вдалося підключитися до сервера.");
            }

            using (response)
            {
                if (!response.IsSuccessStatusCode)
                {
                    if (response.StatusCode == HttpStatusCode.NotFound)
                    {
                        throw new HttpApiException((int)response.StatusCode, "Помилка HTTP 404. Ресурс не знайдено.");
                    }

                    throw new HttpApiException(
                        (int)response.StatusCode,
                        $"Помилка HTTP {(int)response.StatusCode}. Сервер повернув неуспішну відповідь.");
                }

                string jsonResponse = await response.Content.ReadAsStringAsync();

                try
                {
                    var options = new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    };

                    var posts = JsonSerializer.Deserialize<List<Post>>(jsonResponse, options);
                    if (posts == null)
                    {
                        throw new InvalidApiDataException("Сервер повернув порожню або некоректну відповідь.");
                    }

                    return posts;
                }
                catch (JsonException)
                {
                    throw new InvalidApiDataException("Некоректний формат даних у відповіді сервера.");
                }
            }
        }
    }

    public class NetworkUnavailableException : Exception
    {
        public NetworkUnavailableException(string message) : base(message) { }
    }

    public class HttpApiException : Exception
    {
        public int StatusCode { get; }

        public HttpApiException(int statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public class InvalidApiDataException : Exception
    {
        public InvalidApiDataException(string message) : base(message) { }
    }
}
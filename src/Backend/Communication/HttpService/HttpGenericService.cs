using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using HttpService.Exceptions;

namespace HttpService
{
    public class HttpGenericService : IHttpService
    {
        private HttpClient _httpClient;
        public HttpGenericService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task Delete(string uri, string savedToken) =>
            await SendRequestAsync(uri, null, savedToken, "Delete");

        public async Task<T> Get<T>(string uri, string savedToken) =>
            await SendRequestAsync<T>(uri, null, savedToken, "Get");

        public async Task<List<T>> GetAll<T>(string uri, string savedToken) =>
            await SendRequestAsync<List<T>>(uri, null, savedToken, "Get");

        public async Task Patch(string uri, object body, string savedToken) =>
            await SendRequestAsync(uri, body, savedToken, "Patch");

        public async Task Post(string uri, object body, string savedToken) =>
            await SendRequestAsync(uri, body, savedToken, "Post");

        public async Task<T> Post<T>(string uri, object body, string savedToken) =>
            await SendRequestAsync<T>(uri, body, savedToken, "Post");

        public async Task Put(string uri, object body, string savedToken) =>
            await SendRequestAsync(uri, body, savedToken, "Put");

        public async Task<T> Put<T>(string uri, object body, string savedToken) =>
            await SendRequestAsync<T>(uri, body, savedToken, "Put");

        private async Task SendRequestAsync(string uri, object? body, string savedToken, string requestType)
        {
            var request = requestType switch
            {
                nameof(HttpMethod.Delete) => new HttpRequestMessage(HttpMethod.Delete, uri),
                nameof(HttpMethod.Get) => new HttpRequestMessage(HttpMethod.Get, uri),
                nameof(HttpMethod.Patch) => new HttpRequestMessage(HttpMethod.Patch, uri),
                nameof(HttpMethod.Post) => new HttpRequestMessage(HttpMethod.Post, uri),
                nameof(HttpMethod.Put) => new HttpRequestMessage(HttpMethod.Put, uri),
                _ => throw new ArgumentException($"Invalid request type: {requestType}")
            };

            if (savedToken != null)
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", savedToken);
            }

            if (body != null)
            {
                var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
                request.Content = content;
            }

            await _httpClient.SendAsync(request);
        }

        private async Task<T> SendRequestAsync<T>(string uri, object? body, string savedToken, string requestType)
        {

            var request = requestType switch
            {
                nameof(HttpMethod.Delete) => new HttpRequestMessage(HttpMethod.Delete, uri),
                nameof(HttpMethod.Get) => new HttpRequestMessage(HttpMethod.Get, uri),
                nameof(HttpMethod.Patch) => new HttpRequestMessage(HttpMethod.Patch, uri),
                nameof(HttpMethod.Post) => new HttpRequestMessage(HttpMethod.Post, uri),
                nameof(HttpMethod.Put) => new HttpRequestMessage(HttpMethod.Put, uri),
                _ => throw new ArgumentException($"Invalid request type: {requestType}")
            };

            if (savedToken != null) 
            {
               request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", savedToken);
            }

            if (body != null)
            {
                var content = new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json");
                request.Content = content;
            }

            var response = await _httpClient.SendAsync(request);


            return await response.Content.ReadFromJsonAsync<T>() ?? throw new HttpServiceException($"There was an error in the HttpService, status code - {response.StatusCode}");
        }
    }

}
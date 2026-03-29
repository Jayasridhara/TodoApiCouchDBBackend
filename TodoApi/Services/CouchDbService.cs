using System.Text;
using System.Text.Json;
using TodoApi.Models;

namespace TodoApi.Services
{
    public class CouchDbService
    {
        private readonly HttpClient _httpClient;
        private readonly string _dbUrl = "http://127.0.0.1:5984/todos";

        public CouchDbService(HttpClient httpClient)
        {
            _httpClient = httpClient;

            var byteArray = Encoding.ASCII.GetBytes("admin:admin");
            _httpClient.DefaultRequestHeaders.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Basic",
                    Convert.ToBase64String(byteArray));
        }

        public async Task<HttpResponseMessage> GetAllTodos()
        {
            try
            {
                return await _httpClient.GetAsync($"{_dbUrl}/_all_docs?include_docs=true");
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Server error: {ex.Message}")
                };

            }
        }

        public async Task<HttpResponseMessage> CreateTodo(Todo todo)
        {
            try
            {
                var json = JsonSerializer.Serialize(todo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                return await _httpClient.PostAsync(_dbUrl, content);
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Server error: {ex.Message}")
                };
            }
        }

        public async Task<HttpResponseMessage> UpdateTodo(string id, Todo todo)
        {
            try
            {
                var getResponse = await _httpClient.GetAsync($"{_dbUrl}/{id}");

                if (!getResponse.IsSuccessStatusCode)
                    return getResponse;

                var existingDoc = await getResponse.Content.ReadAsStringAsync();
                var existingTodo = JsonSerializer.Deserialize<Todo>(existingDoc);

                if (existingTodo == null || existingTodo._rev == null)
                {
                    return new HttpResponseMessage(System.Net.HttpStatusCode.BadRequest)
                    {
                        Content = new StringContent("Invalid document data")
                    };
                }

                todo._id = id;
                todo._rev = existingTodo._rev;

                var json = JsonSerializer.Serialize(todo);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                return await _httpClient.PutAsync($"{_dbUrl}/{id}", content);
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Server error: {ex.Message}")
                };
            }
        }

        public async Task<HttpResponseMessage> DeleteTodo(string id, string rev)
        {
            try
            {
                return await _httpClient.DeleteAsync($"{_dbUrl}/{id}?rev={rev}");
            }
            catch (Exception ex)
            {
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError)
                {
                    Content = new StringContent($"Server error: {ex.Message}")
                };
            }
        }

    }
}
using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly CouchDbService _service;

        public TodoController(CouchDbService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetTodos()
        {
            var response = await _service.GetAllTodos();
            var content = await response.Content.ReadAsStringAsync();
            var json = System.Text.Json.JsonSerializer.Deserialize<object>(content);
            
            return StatusCode((int)response.StatusCode, json);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo(Todo todo)
        {
            var response = await _service.CreateTodo(todo);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo(string id, Todo todo)
        {
            var response = await _service.UpdateTodo(id, todo);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(string id, string rev)
        {
            var response = await _service.DeleteTodo(id, rev);
            var content = await response.Content.ReadAsStringAsync();

            return StatusCode((int)response.StatusCode, content);
        }

    }
}
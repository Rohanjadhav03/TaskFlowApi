using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Services;

namespace TaskFlowWebApi.Controllers
{
    [ApiController]
    [Route("tasks")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _service;

        public TaskController(ITaskService service)
        {
            _service = service;
        }

        private int GetUserId()
        {
            return int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }

        [HttpGet]
        public async Task<IActionResult> GetTasks()
        {
            var userId = GetUserId();
            var tasks = await _service.GetTasks(userId);
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTask(int id)
        {
            var userId = GetUserId();
            var task = await _service.GetTask(id, userId);

            if (task == null)
                return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask(TaskCreateDto dto)
        {
            var userId = GetUserId();
            var task = await _service.CreateTask(dto, userId);
            return Ok(task);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(int id, TaskUpdateDto dto)
        {
            var userId = GetUserId();
            var success = await _service.UpdateTask(id, dto, userId);

            if (!success)
                return NotFound();

            return Ok("Task updated");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(int id)
        {
            var userId = GetUserId();
            var success = await _service.DeleteTask(id, userId);

            if (!success)
                return NotFound();

            return Ok("Task deleted");
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterTasks(
    [FromQuery] string? status,
    [FromQuery] string? category,
    [FromQuery] string? priority,
    [FromQuery] string? search)
        {
            var userId = GetUserId();
            var tasks = await _service.Filter(userId, status, category, priority, search);

            return Ok(tasks);
        }
    }
}

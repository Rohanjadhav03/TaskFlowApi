using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Models;
using TaskFlowWebApi.Repositories;

namespace TaskFlowWebApi.Services
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _repo;

        public TaskService(ITaskRepository repo)
        {
            _repo = repo;
        }

        public Task<List<TaskItem>> GetTasks(int userId)
        {
            return _repo.GetTasksForUser(userId);
        }

        public Task<TaskItem?> GetTask(int id, int userId)
        {
            return _repo.GetTaskById(id, userId);
        }

        public async Task<TaskItem> CreateTask(TaskCreateDto dto, int userId)
        {
            var task = new TaskItem
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                Status = "Pending",
                CreatedAt = DateTime.UtcNow,
                UserId = userId
            };

            await _repo.AddTask(task);
            return task;
        }

        public async Task<bool> UpdateTask(int id, TaskUpdateDto dto, int userId)
        {
            var task = await _repo.GetTaskById(id, userId);

            if (task == null)
                return false;

            task.Title = dto.Title;
            task.Description = dto.Description;
            task.Category = dto.Category;
            task.Priority = dto.Priority;
            task.Status = dto.Status;
            task.DueDate = dto.DueDate;

            await _repo.UpdateTask(task);
            return true;
        }

        public async Task<bool> DeleteTask(int id, int userId)
        {
            var task = await _repo.GetTaskById(id, userId);

            if (task == null)
                return false;

            await _repo.DeleteTask(task);
            return true;
        }

        public Task<List<TaskItem>> Filter(int userId, string? status, string? category, string? priority, string? search)
        {
            return _repo.FilterTasks(userId, status, category, priority, search);
        }
    }
}

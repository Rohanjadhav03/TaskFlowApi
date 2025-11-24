using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Models;

namespace TaskFlowWebApi.Services
{
    public interface ITaskService
    {
        Task<List<TaskItem>> GetTasks(int userId);
        Task<TaskItem?> GetTask(int id, int userId);
        Task<TaskItem> CreateTask(TaskCreateDto dto, int userId);
        Task<bool> UpdateTask(int id, TaskUpdateDto dto, int userId);
        Task<bool> DeleteTask(int id, int userId);

        Task<List<TaskItem>> Filter(int userId, string? status, string? category, string? priority, string? search);
    }
}

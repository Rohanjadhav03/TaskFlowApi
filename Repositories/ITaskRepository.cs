using TaskFlowWebApi.Models;

namespace TaskFlowWebApi.Repositories
{
    public interface ITaskRepository
    {
        Task<List<TaskItem>> GetTasksForUser(int userId);
        Task<TaskItem?> GetTaskById(int id, int userId);
        Task AddTask(TaskItem task);
        Task UpdateTask(TaskItem task);
        Task DeleteTask(TaskItem task);

        Task<List<TaskItem>> FilterTasks(int userId, string? status, string? category, string? priority, string? search);
    }
}

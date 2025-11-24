using Microsoft.EntityFrameworkCore;
using TaskFlowWebApi.Data;
using TaskFlowWebApi.Models;

namespace TaskFlowWebApi.Repositories
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _db;

        public TaskRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<List<TaskItem>> GetTasksForUser(int userId)
        {
            return _db.Tasks
                .Where(t => t.UserId == userId)
                .ToListAsync();
        }

        public Task<TaskItem?> GetTaskById(int id, int userId)
        {
            return _db.Tasks
                .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);
        }

        public async Task AddTask(TaskItem task)
        {
            _db.Tasks.Add(task);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateTask(TaskItem task)
        {
            _db.Tasks.Update(task);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteTask(TaskItem task)
        {
            _db.Tasks.Remove(task);
            await _db.SaveChangesAsync();
        }

        public async Task<List<TaskItem>> FilterTasks(int userId, string? status, string? category, string? priority, string? search)
        {
            var query = _db.Tasks.Where(t => t.UserId == userId).AsQueryable();

            if (!string.IsNullOrEmpty(status))
                query = query.Where(t => t.Status == status);

            if (!string.IsNullOrEmpty(category))
                query = query.Where(t => t.Category == category);

            if (!string.IsNullOrEmpty(priority))
                query = query.Where(t => t.Priority == priority);

            if (!string.IsNullOrEmpty(search))
                query = query.Where(t =>
                    t.Title.Contains(search) ||
                    t.Description.Contains(search)
                );

            return await query.ToListAsync();
        }
    }
}

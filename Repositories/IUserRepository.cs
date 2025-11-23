using TaskFlowWebApi.Models;

namespace TaskFlowWebApi.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsername(string username);
        Task AddUser(User user);
    }
}

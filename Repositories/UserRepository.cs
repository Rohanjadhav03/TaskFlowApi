using System;
using TaskFlowWebApi.Models;
using Microsoft.EntityFrameworkCore;
using TaskFlowWebApi.Data;

namespace TaskFlowWebApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _db;

        public UserRepository(AppDbContext db)
        {
            _db = db;
        }

        public Task<User?> GetByUsername(string username)
        {
            return _db.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUser(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
    }
}

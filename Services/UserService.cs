using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Helpers;
using TaskFlowWebApi.Models;
using TaskFlowWebApi.Repositories;

namespace TaskFlowWebApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task<bool> Register(UserRegisterDto dto)
        {
            var existing = await _repo.GetByUsername(dto.Username);

            if (existing != null)
                return false;

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                PasswordHash = PasswordHasher.HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddUser(user);
            return true;
        }

        public async Task<User?> ValidateUser(UserLoginDto dto)
        {
            var user = await _repo.GetByUsername(dto.Username);

            if (user == null)
                return null;

            var hash = PasswordHasher.HashPassword(dto.Password);

            return hash == user.PasswordHash ? user : null;
        }
    }
}

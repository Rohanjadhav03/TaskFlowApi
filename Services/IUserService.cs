using TaskFlowWebApi.Dtos;
using TaskFlowWebApi.Models;

namespace TaskFlowWebApi.Services
{
    public interface IUserService
    {
        Task<bool> Register(UserRegisterDto dto);
        Task<User?> ValidateUser(UserLoginDto dto);
    }
}

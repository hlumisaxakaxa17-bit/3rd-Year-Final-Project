using FoodRescue.API.DTOs;

namespace FoodRescue.API.Interfaces
{
    public interface IAuthService
    {
        Task<bool> Register(RegisterDto dto);
        Task<string?> Login(LoginDto dto);
    }
}

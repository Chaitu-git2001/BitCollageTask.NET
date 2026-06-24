using BitCollageTask.DTOs;
using System.Threading.Tasks;

namespace BitCollageTask.Services.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message, int EmployeeId)> RegisterAsync(UserRegisterDto dto);
        Task<(bool Success, string Message, AuthResponseDto? Response)> LoginAsync(UserLoginDto dto);
        Task SeedAsync();
    }
}

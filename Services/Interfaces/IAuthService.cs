using System.Security.Claims;
using AiStudyAssistantApi.Models.DTOs;

namespace AiStudyAssistantApi.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponseDto> RegisterAsync(RegisterDto dto);

        Task<AuthResponseDto> LoginAsync(LoginDto dto);

        Task<UserDto?> GetCurrentUserAsync(ClaimsPrincipal principal);
    }
}

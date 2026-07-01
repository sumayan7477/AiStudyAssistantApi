using AiStudyAssistantApi.Models.Identity;

namespace AiStudyAssistantApi.Services.Interfaces
{
    public interface IJwtService
    {
        Task<string> CreateTokenAsync(ApplicationUser user);
    }
}

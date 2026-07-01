namespace AiStudyAssistantApi.Models.DTOs
{
    public class ProfileDto
    {
        public string Id { get; set; } = "";

        public string FullName { get; set; } = "";

        public string Email { get; set; } = "";

        public string? Bio { get; set; }

        public string? ProfilePicture { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

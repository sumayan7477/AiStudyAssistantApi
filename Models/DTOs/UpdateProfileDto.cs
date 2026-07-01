using System.ComponentModel.DataAnnotations;

namespace AiStudyAssistantApi.Models.DTOs
{
    public class UpdateProfileDto
    {
        [Required]
        [MaxLength(100)]
        public string FullName { get; set; } = "";

        [MaxLength(500)]
        public string? Bio { get; set; }

        [Url]
        public string? ProfilePicture { get; set; }
    }
}

using System.ComponentModel.DataAnnotations;

namespace FinShark.Api.DTOs.Comments
{
    public class UpdateCommentDto
    {
        [Required]

        public string Title { get; set; } = string.Empty;
        [Required]

        public string Content { get; set; } = string.Empty;
    }
}

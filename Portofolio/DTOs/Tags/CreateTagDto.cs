using System.ComponentModel.DataAnnotations;

namespace Portofolio.DTOs.Tags
{
    public class CreateTagDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
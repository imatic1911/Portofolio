using System.ComponentModel.DataAnnotations;

namespace Portofolio.DTOs.Tags
{
    public class UpdateTagDto
    {
        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
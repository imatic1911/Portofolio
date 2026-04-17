using System.ComponentModel.DataAnnotations;

namespace Portofolio.DTOs.Albums
{
    public class CreateAlbumDto
    {
        [Required]
        [MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }
    }
}
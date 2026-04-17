using System.ComponentModel.DataAnnotations;

namespace Portofolio.DTOs.Photos
{
    public class CreatePhotoDto
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [Required]
        public DateTime TakenAt { get; set; }

        public bool IsPublic { get; set; } = true;

        [Required]
        public int UserId { get; set; }

        [Required]
        public int AlbumId { get; set; }

        [Required]
        public int CategoryId { get; set; }
    }
}
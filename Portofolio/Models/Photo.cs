using Portofolio.Models;
using System.ComponentModel.DataAnnotations;

namespace Portofolio.Models;

public class Photo
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    [Required, MaxLength(500)]
    public string ImageUrl { get; set; } = string.Empty;

    public DateTime TakenAt { get; set; }
    public bool IsPublic { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User? User { get; set; }

    public int AlbumId { get; set; }
    public Album? Album { get; set; }

    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    public ICollection<PhotoTag> PhotoTags { get; set; } = new List<PhotoTag>();
}
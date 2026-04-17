using Portofolio.Models;
using System.ComponentModel.DataAnnotations;

namespace Portofolio.Models;

public class Album
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(1000)]
    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int UserId { get; set; }
    public User? User { get; set; }

    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}
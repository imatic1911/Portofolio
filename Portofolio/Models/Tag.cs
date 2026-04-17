using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Portofolio.Models;

[Index(nameof(Name), IsUnique = true)]
public class Tag
{
    public int Id { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    public ICollection<PhotoTag> PhotoTags { get; set; } = new List<PhotoTag>();
}
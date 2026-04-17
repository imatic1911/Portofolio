using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Portofolio.Models;

[Index(nameof(Name), IsUnique = true)]
public class Category
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}
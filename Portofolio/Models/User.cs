using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Portofolio.Models;

[Index(nameof(Email), IsUnique = true)]
public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [Required, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Role { get; set; } = "User";

    public ICollection<Album> Albums { get; set; } = new List<Album>();
    public ICollection<Photo> Photos { get; set; } = new List<Photo>();
}
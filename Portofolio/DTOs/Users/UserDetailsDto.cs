namespace Portofolio.DTOs.Users
{
    public class UserDetailsDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public List<string> Albums { get; set; } = new();
        public List<string> Photos { get; set; } = new();
    }
}
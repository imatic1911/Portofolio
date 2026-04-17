namespace Portofolio.DTOs.Photos
{
    public class PhotoDetailsDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ImageUrl { get; set; } = string.Empty;
        public DateTime TakenAt { get; set; }
        public bool IsPublic { get; set; }
        public DateTime CreatedAt { get; set; }

        public int UserId { get; set; }
        public string UserFullName { get; set; } = string.Empty;

        public int AlbumId { get; set; }
        public string AlbumName { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;

        public List<string> Tags { get; set; } = new();
    }
}
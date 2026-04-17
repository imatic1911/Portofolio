using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portofolio.DTOs.Photos;
using Portofolio.Models;

namespace Portofolio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PhotoController : ControllerBase
    {
        private readonly DataContext _context;

        public PhotoController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PhotoDto>>> GetPhotos(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int? categoryId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] string? sortOrder = "asc")
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 50) pageSize = 50;

            var query = _context.Photos
                .Include(p => p.User)
                .Include(p => p.Album)
                .Include(p => p.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                query = query.Where(p => p.CategoryId == categoryId.Value);
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (sortBy.ToLower() == "takenat")
                {
                    query = sortOrder?.ToLower() == "desc"
                        ? query.OrderByDescending(p => p.TakenAt)
                        : query.OrderBy(p => p.TakenAt);
                }
                else
                {
                    query = query.OrderBy(p => p.Id);
                }
            }
            else
            {
                query = query.OrderBy(p => p.Id);
            }

            var photos = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(p => new PhotoDto
                {
                    Id = p.Id,
                    Title = p.Title,
                    Description = p.Description,
                    ImageUrl = p.ImageUrl,
                    TakenAt = p.TakenAt,
                    IsPublic = p.IsPublic,
                    CreatedAt = p.CreatedAt,
                    UserId = p.UserId,
                    UserFullName = p.User != null ? p.User.FirstName + " " + p.User.LastName : "",
                    AlbumId = p.AlbumId,
                    AlbumName = p.Album != null ? p.Album.Name : "",
                    CategoryId = p.CategoryId,
                    CategoryName = p.Category != null ? p.Category.Name : ""
                })
                .ToListAsync();

            return Ok(photos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PhotoDetailsDto>> GetPhoto(int id)
        {
            var photo = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.Album)
                .Include(p => p.Category)
                .Include(p => p.PhotoTags)
                    .ThenInclude(pt => pt.Tag)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (photo == null)
                return NotFound("Fotografija nije pronađena.");

            var result = new PhotoDetailsDto
            {
                Id = photo.Id,
                Title = photo.Title,
                Description = photo.Description,
                ImageUrl = photo.ImageUrl,
                TakenAt = photo.TakenAt,
                IsPublic = photo.IsPublic,
                CreatedAt = photo.CreatedAt,
                UserId = photo.UserId,
                UserFullName = photo.User != null ? photo.User.FirstName + " " + photo.User.LastName : "",
                AlbumId = photo.AlbumId,
                AlbumName = photo.Album != null ? photo.Album.Name : "",
                CategoryId = photo.CategoryId,
                CategoryName = photo.Category != null ? photo.Category.Name : "",
                Tags = photo.PhotoTags
                    .Where(pt => pt.Tag != null)
                    .Select(pt => pt.Tag!.Name)
                    .ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<PhotoDto>> CreatePhoto(CreatePhotoDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            var albumExists = await _context.Albums.AnyAsync(a => a.Id == dto.AlbumId);
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);

            if (!userExists) return BadRequest("User ne postoji.");
            if (!albumExists) return BadRequest("Album ne postoji.");
            if (!categoryExists) return BadRequest("Category ne postoji.");

            var photo = new Photo
            {
                Title = dto.Title,
                Description = dto.Description,
                ImageUrl = dto.ImageUrl,
                TakenAt = dto.TakenAt,
                IsPublic = dto.IsPublic,
                CreatedAt = DateTime.UtcNow,
                UserId = dto.UserId,
                AlbumId = dto.AlbumId,
                CategoryId = dto.CategoryId
            };

            _context.Photos.Add(photo);
            await _context.SaveChangesAsync();

            var created = await _context.Photos
                .Include(p => p.User)
                .Include(p => p.Album)
                .Include(p => p.Category)
                .FirstAsync(p => p.Id == photo.Id);

            return CreatedAtAction(nameof(GetPhoto), new { id = photo.Id }, new PhotoDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                ImageUrl = created.ImageUrl,
                TakenAt = created.TakenAt,
                IsPublic = created.IsPublic,
                CreatedAt = created.CreatedAt,
                UserId = created.UserId,
                UserFullName = created.User != null ? created.User.FirstName + " " + created.User.LastName : "",
                AlbumId = created.AlbumId,
                AlbumName = created.Album != null ? created.Album.Name : "",
                CategoryId = created.CategoryId,
                CategoryName = created.Category != null ? created.Category.Name : ""
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdatePhoto(int id, UpdatePhotoDto dto)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
                return NotFound("Fotografija nije pronađena.");

            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            var albumExists = await _context.Albums.AnyAsync(a => a.Id == dto.AlbumId);
            var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);

            if (!userExists) return BadRequest("User ne postoji.");
            if (!albumExists) return BadRequest("Album ne postoji.");
            if (!categoryExists) return BadRequest("Category ne postoji.");

            photo.Title = dto.Title;
            photo.Description = dto.Description;
            photo.ImageUrl = dto.ImageUrl;
            photo.TakenAt = dto.TakenAt;
            photo.IsPublic = dto.IsPublic;
            photo.UserId = dto.UserId;
            photo.AlbumId = dto.AlbumId;
            photo.CategoryId = dto.CategoryId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeletePhoto(int id)
        {
            var photo = await _context.Photos.FindAsync(id);

            if (photo == null)
                return NotFound("Fotografija nije pronađena.");

            _context.Photos.Remove(photo);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portofolio.DTOs.Albums;
using Portofolio.Models;

namespace Portofolio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlbumController : ControllerBase
    {
        private readonly DataContext _context;

        public AlbumController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlbumDto>>> GetAlbums()
        {
            var albums = await _context.Albums
                .Include(a => a.User)
                .Select(a => new AlbumDto
                {
                    Id = a.Id,
                    Name = a.Name,
                    Description = a.Description,
                    CreatedAt = a.CreatedAt,
                    UserId = a.UserId,
                    UserFullName = a.User != null ? a.User.FirstName + " " + a.User.LastName : ""
                })
                .ToListAsync();

            return Ok(albums);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<AlbumDetailsDto>> GetAlbum(int id)
        {
            var album = await _context.Albums
                .Include(a => a.User)
                .Include(a => a.Photos)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (album == null)
                return NotFound("Album nije pronađen.");

            var result = new AlbumDetailsDto
            {
                Id = album.Id,
                Name = album.Name,
                Description = album.Description,
                CreatedAt = album.CreatedAt,
                UserId = album.UserId,
                UserFullName = album.User != null ? album.User.FirstName + " " + album.User.LastName : "",
                Photos = album.Photos.Select(p => p.Title).ToList()
            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<AlbumDto>> CreateAlbum(CreateAlbumDto dto)
        {
            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return BadRequest("User ne postoji.");

            var album = new Album
            {
                Name = dto.Name,
                Description = dto.Description,
                UserId = dto.UserId,
                CreatedAt = DateTime.UtcNow
            };

            _context.Albums.Add(album);
            await _context.SaveChangesAsync();

            var user = await _context.Users.FindAsync(dto.UserId);

            return CreatedAtAction(nameof(GetAlbum), new { id = album.Id }, new AlbumDto
            {
                Id = album.Id,
                Name = album.Name,
                Description = album.Description,
                CreatedAt = album.CreatedAt,
                UserId = album.UserId,
                UserFullName = user != null ? user.FirstName + " " + user.LastName : ""
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateAlbum(int id, UpdateAlbumDto dto)
        {
            var album = await _context.Albums.FindAsync(id);

            if (album == null)
                return NotFound("Album nije pronađen.");

            var userExists = await _context.Users.AnyAsync(u => u.Id == dto.UserId);
            if (!userExists)
                return BadRequest("User ne postoji.");

            album.Name = dto.Name;
            album.Description = dto.Description;
            album.UserId = dto.UserId;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteAlbum(int id)
        {
            var album = await _context.Albums.FindAsync(id);

            if (album == null)
                return NotFound("Album nije pronađen.");

            _context.Albums.Remove(album);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
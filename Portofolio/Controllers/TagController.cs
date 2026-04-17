using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portofolio.DTOs.Tags;
using Portofolio.Models;

namespace Portofolio.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TagController : ControllerBase
    {
        private readonly DataContext _context;

        public TagController(DataContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TagDto>>> GetTags()
        {
            var tags = await _context.Tags
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .ToListAsync();

            return Ok(tags);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TagDto>> GetTag(int id)
        {
            var tag = await _context.Tags
                .Where(t => t.Id == id)
                .Select(t => new TagDto
                {
                    Id = t.Id,
                    Name = t.Name
                })
                .FirstOrDefaultAsync();

            if (tag == null)
                return NotFound("Tag nije pronađen.");

            return Ok(tag);
        }

        [HttpPost]
        public async Task<ActionResult<TagDto>> CreateTag(CreateTagDto dto)
        {
            var exists = await _context.Tags.AnyAsync(t => t.Name == dto.Name);
            if (exists)
                return BadRequest("Tag s tim nazivom već postoji.");

            var tag = new Tag
            {
                Name = dto.Name
            };

            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetTag), new { id = tag.Id }, new TagDto
            {
                Id = tag.Id,
                Name = tag.Name
            });
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateTag(int id, UpdateTagDto dto)
        {
            var tag = await _context.Tags.FindAsync(id);

            if (tag == null)
                return NotFound("Tag nije pronađen.");

            tag.Name = dto.Name;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteTag(int id)
        {
            var tag = await _context.Tags.FindAsync(id);

            if (tag == null)
                return NotFound("Tag nije pronađen.");

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Portofolio.Models;

namespace Portofolio.Controllers
{
    [Route("api/photos/{photoId}/tags")]
    [ApiController]
    public class PhotoTagController : ControllerBase
    {
        private readonly DataContext _context;

        public PhotoTagController(DataContext context)
        {
            _context = context;
        }

        [HttpPost("{tagId}")]
        public async Task<ActionResult> AddTagToPhoto(int photoId, int tagId)
        {
            var photoExists = await _context.Photos.AnyAsync(p => p.Id == photoId);
            var tagExists = await _context.Tags.AnyAsync(t => t.Id == tagId);

            if (!photoExists)
                return NotFound("Fotografija nije pronađena.");

            if (!tagExists)
                return NotFound("Tag nije pronađen.");

            var exists = await _context.PhotoTags.AnyAsync(pt => pt.PhotoId == photoId && pt.TagId == tagId);
            if (exists)
                return BadRequest("Tag je već dodan toj fotografiji.");

            var photoTag = new PhotoTag
            {
                PhotoId = photoId,
                TagId = tagId
            };

            _context.PhotoTags.Add(photoTag);
            await _context.SaveChangesAsync();

            return Ok("Tag uspješno dodan fotografiji.");
        }

        [HttpDelete("{tagId}")]
        public async Task<ActionResult> RemoveTagFromPhoto(int photoId, int tagId)
        {
            var photoTag = await _context.PhotoTags
                .FirstOrDefaultAsync(pt => pt.PhotoId == photoId && pt.TagId == tagId);

            if (photoTag == null)
                return NotFound("Poveznica između fotografije i taga nije pronađena.");

            _context.PhotoTags.Remove(photoTag);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
using System.Security.Claims;
using DocumentManagerApi.Data;
using DocumentManagerApi.Dtos.Documents;
using DocumentManagerApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentManagerApi.Controllers
{
    [ApiController]
    [Route("api/documents")]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly AppDbContext _db;

        public DocumentsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var role = User.FindFirstValue(ClaimTypes.Role);

            IQueryable<Document> query = _db.Documents.Include(x => x.Owner);

            if (role == "Admin")
            {
                // Admin видит все
            }
            else if (role == "Manager")
            {
                query = query.Where(x => x.IsPublic || x.OwnerId == userId);
            }
            else
            {
                query = query.Where(x => x.IsPublic);
            }

            var documents = await query
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new DocumentListItemResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    IsPublic = x.IsPublic,
                    OwnerName = x.Owner != null ? x.Owner.Username : string.Empty,
                    CreatedAt = x.CreatedAt
                })
                .ToListAsync();

            return Ok(documents);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Create(CreateDocumentRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 100)
            {
                return BadRequest("Invalid title");
            }

            if (request.Content.Length > 5000)
            {
                return BadRequest("Content is too long");
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var document = new Document
            {
                Title = request.Title.Trim(),
                Content = request.Content,
                IsPublic = request.IsPublic,
                IsDeleted = false,
                OwnerId = userId,
                CreatedAt = DateTime.UtcNow
            };

            _db.Documents.Add(document);
            await _db.SaveChangesAsync();

            var result = await _db.Documents
                .Include(x => x.Owner)
                .Where(x => x.Id == document.Id)
                .Select(x => new DocumentListItemResponse
                {
                    Id = x.Id,
                    Title = x.Title,
                    IsPublic = x.IsPublic,
                    OwnerName = x.Owner != null ? x.Owner.Username : string.Empty,
                    CreatedAt = x.CreatedAt
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetAll), new { id = document.Id }, result);
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> Delete(int id)
        {
            var document = await _db.Documents.IgnoreQueryFilters().FirstOrDefaultAsync(x => x.Id == id);
            if (document is null)
            {
                return NotFound();
            }

            var role = User.FindFirstValue(ClaimTypes.Role);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (role == "Manager" && document.OwnerId != userId)
            {
                return Forbid();
            }

            document.IsDeleted = true;
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}

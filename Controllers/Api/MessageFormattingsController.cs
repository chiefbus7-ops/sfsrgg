using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Glory77.Data;
using Inspinia.Models;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class MessageFormattingsController : ControllerBase
    {
        private readonly ApplicationDbContext _db;
        public MessageFormattingsController(ApplicationDbContext db) => _db = db;

        [HttpGet("list")]
        public async Task<IActionResult> List()
        {
            var items = await _db.MessageFormattings
                .OrderByDescending(x => x.UpdateDate)
                .Select(x => new {
                    x.Id,
                    Key = x.MessageTitle,
                    Content = x.MessageContent,
                    x.MessageType,
                    x.Status,
                    x.Notes
                })
                .ToListAsync();
            return Ok(items);
        }

        public class SaveDto
        {
            public string Key { get; set; } = "";
            public string Content { get; set; } = "";
            public string? Type { get; set; }
            public int Status { get; set; } = 1;
            public string? Notes { get; set; }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SaveDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Key) || string.IsNullOrWhiteSpace(dto.Content))
                return BadRequest("Key and Content are required.");

            var entity = new MessageFormatting
            {
                MessageTitle = dto.Key.Trim(),
                MessageContent = dto.Content,
                MessageType = dto.Type ?? "",
                Status = dto.Status,
                Notes = dto.Notes ?? "",
                CreateDate = DateTime.UtcNow,
                UpdateDate = DateTime.UtcNow
            };
            _db.MessageFormattings.Add(entity);
            await _db.SaveChangesAsync();
            return Ok(new { entity.Id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SaveDto dto)
        {
            var entity = await _db.MessageFormattings.FindAsync(id);
            if (entity == null) return NotFound();
            if (!string.IsNullOrWhiteSpace(dto.Key)) entity.MessageTitle = dto.Key.Trim();
            if (!string.IsNullOrWhiteSpace(dto.Content)) entity.MessageContent = dto.Content;
            entity.MessageType = dto.Type ?? entity.MessageType;
            entity.Status = dto.Status;
            entity.Notes = dto.Notes ?? entity.Notes;
            entity.UpdateDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}

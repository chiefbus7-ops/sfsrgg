using System.Security.Claims;
using Glory77.Data;
using Glory77.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Glory77.Controllers.Api
{
    [ApiController]
    [Route("api/messages")]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public MessagesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("{clientId:int}")]
        public async Task<IActionResult> GetConversation(int clientId)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized(new { error = "User not authenticated" });

            var messages = await _context.ChatMessages
                .Where(m => (m.SenderId == currentUserId && m.ReceiverId == clientId) ||
                            (m.SenderId == clientId && m.ReceiverId == currentUserId))
                .OrderBy(m => m.CreatedAt)
                .ToListAsync();

            return Ok(messages);
        }

        public class SendMessageRequest
        {
            public int ReceiverId { get; set; }
            public string Message { get; set; } = string.Empty;
        }

        [HttpPost]
        public async Task<IActionResult> SendMessage([FromBody] SendMessageRequest request)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null)
                return Unauthorized(new { error = "User not authenticated" });

            if (request.ReceiverId <= 0 || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new { error = "Invalid receiver or empty message" });

            var message = new ChatMessage
            {
                SenderId = currentUserId.Value,
                ReceiverId = request.ReceiverId,
                Message = request.Message.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();

            return Ok(message);
        }

        private int? GetCurrentUserId()
        {
            var idClaim = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idClaim, out var id)) return id;
            return null;
        }
    }
}
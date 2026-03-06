using System.Security.Claims;
using Glory77.Data;
using Glory77.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Glory77.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {
        private readonly ApplicationDbContext _context;

        public ChatHub(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task SendMessage(int receiverId, string message)
        {
            var currentUserId = GetCurrentUserId();
            if (currentUserId == null || string.IsNullOrWhiteSpace(message))
                return;

            var chat = new ChatMessage
            {
                SenderId = currentUserId.Value,
                ReceiverId = receiverId,
                Message = message.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            _context.ChatMessages.Add(chat);
            await _context.SaveChangesAsync();

            var payload = new
            {
                id = chat.Id,
                senderId = chat.SenderId,
                receiverId = chat.ReceiverId,
                message = chat.Message,
                createdAt = chat.CreatedAt
            };

            // Echo to sender
            await Clients.User(currentUserId.Value.ToString())
                .SendAsync("ReceiveMessage", payload);

            // Send to receiver
            await Clients.User(receiverId.ToString())
                .SendAsync("ReceiveMessage", payload);
        }

        private int? GetCurrentUserId()
        {
            var idClaim = Context.User?.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier)?.Value;
            if (int.TryParse(idClaim, out var id)) return id;
            return null;
        }
    }
}
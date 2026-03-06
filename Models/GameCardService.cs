using System;

namespace Glory77.Models
{
    public class GameCardService
    {
        public int Id { get; set; }
        public string ServiceName { get; set; } = string.Empty;
        public string LinkService { get; set; } = string.Empty;
        public bool SendSms { get; set; }
        public string? SmsTemplate { get; set; }
        public string? Fields { get; set; } // comma-separated values
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
    }
}

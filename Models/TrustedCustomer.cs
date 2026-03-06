using System;

namespace Glory77.Models
{
    public class TrustedCustomer
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string RegNo { get; set; }
        public string RegType { get; set; }
        public DateTime? RegDate { get; set; }
        public string RegPlace { get; set; }
        public DateTime? BirthDate { get; set; }
        public string PicFront { get; set; }
        public string PicBack { get; set; }
        public string PicSelfie { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

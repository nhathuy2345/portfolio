using System;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string SenderName { get; set; }

        [Required, StringLength(200), EmailAddress]
        public string SenderEmail { get; set; }

        [StringLength(200)]
        public string Subject { get; set; }

        [Required, StringLength(2000)]
        public string Message { get; set; }

        public bool IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
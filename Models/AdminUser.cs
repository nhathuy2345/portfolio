using System;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class AdminUser
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string Username { get; set; }

        /// <summary>SHA-256 hex (uppercase) — matches SQL HASHBYTES('SHA2_256', ...) </summary>
        [Required, StringLength(64)]
        public string PasswordHash { get; set; }

        public DateTime? LastLogin { get; set; }
    }
}
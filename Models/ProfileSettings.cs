using System;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class ProfileSettings
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(120)]
        public string FullName { get; set; }

        [StringLength(200)]
        public string Headline { get; set; }

        [StringLength(1000)]
        public string Bio { get; set; }

        [StringLength(120)]
        public string Location { get; set; }

        public bool AvailabilityStatus { get; set; }

        [StringLength(120)]
        public string StatusText { get; set; }

        [StringLength(150)]
        public string Email { get; set; }

        [StringLength(300)]
        public string GithubUrl { get; set; }

        [StringLength(300)]
        public string LinkedinUrl { get; set; }

        public DateTime UpdatedAt { get; set; }
    }
}
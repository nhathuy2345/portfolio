using System;
using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Project
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Title { get; set; }

        [Required, StringLength(160)]
        public string Slug { get; set; }

        [StringLength(400)]
        public string ShortDescription { get; set; }

        /// <summary>Comma-separated. Editable directly in SSMS grid.</summary>
        [StringLength(400)]
        public string TechStack { get; set; }

        [StringLength(300)]
        public string LiveDemoUrl { get; set; }

        [StringLength(300)]
        public string GithubUrl { get; set; }

        [StringLength(400)]
        public string ThumbnailUrl { get; set; }

        public bool IsFeatured { get; set; }

        public int DisplayOrder { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
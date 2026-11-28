using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Skill
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(80)]
        public string Name { get; set; }

        [Required, StringLength(60)]
        public string Category { get; set; }   // Backend | Frontend | Database | Tools

        public int DisplayOrder { get; set; }

        public bool IsVisible { get; set; }
    }
}
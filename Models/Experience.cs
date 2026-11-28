using System.ComponentModel.DataAnnotations;

namespace Portfolio.Models
{
    public class Experience
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(60)]
        public string Period { get; set; }        // "2025 - Present"

        [Required, StringLength(150)]
        public string RoleOrDegree { get; set; }

        [StringLength(150)]
        public string Organization { get; set; }

        [StringLength(600)]
        public string Description { get; set; }

        public int DisplayOrder { get; set; }
    }
}
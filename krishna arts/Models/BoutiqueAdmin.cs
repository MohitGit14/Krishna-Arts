using System.ComponentModel.DataAnnotations;

namespace krishna_arts.Models
{
    public class BoutiqueAdmin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [StringLength(50)]
        public string Designation { get; set; } = "Boutique Manager";

        [StringLength(20)]
        public string AccessLevel { get; set; } = "Standard";

        public DateTime JoinedDate { get; set; } = DateTime.Now;
    }
}

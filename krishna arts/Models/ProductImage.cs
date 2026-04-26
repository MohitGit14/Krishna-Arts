using System.ComponentModel.DataAnnotations;

namespace krishna_arts.Models
{
    public class ProductImage
    {
        public int Id { get; set; }
        
        [Required]
        public string ImageUrl { get; set; } = string.Empty;
        
        public bool IsPrimary { get; set; }
        
        // Foreign Key
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}

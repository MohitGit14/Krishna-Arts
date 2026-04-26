using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace krishna_arts.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string? ProductCode { get; set; }
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;
        
        public string? Description { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal? OriginalPrice { get; set; }
        
        public int Stock { get; set; }
        
        public bool IsFeatured { get; set; }
        
        // Advanced Filtering Attributes
        public string? Fabric { get; set; }
        public string? Color { get; set; }
        public string? Occasion { get; set; }
        public string? Craft { get; set; }
        public string? Region { get; set; }
        public string? Look { get; set; }
        public int? DiscountPercentage { get; set; }
        public string? BaseModelCode { get; set; }
        
        [Column(TypeName = "decimal(3,2)")]
        public decimal Rating { get; set; } = 0;
        public int ReviewCount { get; set; } = 0;
        
        // Foreign Keys
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        
        // Navigation Properties
        public ICollection<ProductImage> Images { get; set; } = new List<ProductImage>();
        public ICollection<Review> Reviews { get; set; } = new List<Review>();
    }
}

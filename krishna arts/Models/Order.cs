using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace krishna_arts.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string? OrderCode { get; set; }
        
        // Foreign Key to ApplicationUser
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }
        
        [MaxLength(50)]
        public string Status { get; set; } = "Pending"; // Pending, Shipped, Delivered, Cancelled
        
        public DateTime CreatedDate { get; set; } = DateTime.Now;
        
        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } = "COD"; // COD, Online (Card/UPI)
        
        public bool IsPaid { get; set; } = false;

        [Required]
        [MaxLength(500)]
        public string ShippingAddress { get; set; } = string.Empty;
        
        // Tracking Information
        [MaxLength(100)]
        public string? TrackingNumber { get; set; }
        
        [MaxLength(100)]
        public string? Carrier { get; set; } // Delivery Partner
        
        public DateTime? EstimatedDeliveryDate { get; set; }
        
        public DateTime? ShippedDate { get; set; }
        
        // Navigation Properties
        public ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}

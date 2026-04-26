using System.ComponentModel.DataAnnotations.Schema;

namespace krishna_arts.Models
{
    public class OrderDetail
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        
        public int Quantity { get; set; }
        
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public string? Size { get; set; }
    }
}

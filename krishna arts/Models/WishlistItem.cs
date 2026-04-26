namespace krishna_arts.Models
{
    public class WishlistItem
    {
        public int Id { get; set; }
        
        // Foreign Keys
        public int WishlistId { get; set; }
        public Wishlist? Wishlist { get; set; }
        
        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}

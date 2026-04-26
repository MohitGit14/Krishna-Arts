namespace krishna_arts.Models
{
    public class Wishlist
    {
        public int Id { get; set; }
        
        // Foreign Key to ApplicationUser
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        // Navigation Properties
        public ICollection<WishlistItem> Items { get; set; } = new List<WishlistItem>();
    }
}

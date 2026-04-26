namespace krishna_arts.Models
{
    public class Cart
    {
        public int Id { get; set; }
        
        // Foreign Key to ApplicationUser
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser? User { get; set; }
        
        // Navigation Properties
        public ICollection<CartItem> Items { get; set; } = new List<CartItem>();
    }
}

using Microsoft.AspNetCore.Identity;

namespace krishna_arts.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Custom properties extending standard IdentityUser
        public string? FullName { get; set; }
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        
        // This is a plain-text password storage (SECURITY RISK)
        public string? PlainPassword { get; set; }
        
        public string? SecurityQuestion { get; set; }
        public string? SecurityAnswer { get; set; }

        // Navigation Properties
        public Cart? Cart { get; set; }
        public Wishlist? Wishlist { get; set; }
        public ICollection<Order> Orders { get; set; } = new List<Order>();
    }
}

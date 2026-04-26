using System.ComponentModel.DataAnnotations;

namespace krishna_arts.ViewModels
{
    // ===== Authentication ViewModels =====
    
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember Me")]
        public bool RememberMe { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full Name is required to personalize your experience.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Name must be at least 3 characters long.")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Full Name should only contain alphabetic characters.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "A valid email address is required for boutique communication.")]
        [EmailAddress(ErrorMessage = "Please provide a valid email format (e.g., name@example.com).")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please secure your account with a password.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters for high-end security.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password choice.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "The passwords provided do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Contact number is required for heritage order recovery.")]
        [Phone]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Please enter a valid 10-digit Indian mobile number starting with 6-9.")]
        [Display(Name = "Contact Number")]
        public string PhoneNumber { get; set; } = string.Empty;
    }

    public class ManageViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone Number")]
        public string? PhoneNumber { get; set; }

        public string? Address { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }

        [Display(Name = "Zip Code")]
        public string? ZipCode { get; set; }
    }

    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;
    }

    public class VerifyOtpViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the 6-digit verification code.")]
        [StringLength(6, MinimumLength = 6, ErrorMessage = "The OTP must be exactly 6 digits.")]
        public string Otp { get; set; } = string.Empty;
    }

    public class VerifyMobileViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the last 4 digits of your registered mobile number.")]
        [StringLength(4, MinimumLength = 4, ErrorMessage = "Verification requires exactly 4 digits.")]
        [RegularExpression(@"^\d{4}$", ErrorMessage = "Please enter numeric digits only.")]
        [Display(Name = "Last 4 Digits of Mobile")]
        public string LastFourDigits { get; set; } = string.Empty;
    }

    public class ResetPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class AdminUserCreateViewModel
    {
        [Required(ErrorMessage = "Full Name is required.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone Number is required.")]
        [Phone]
        public string PhoneNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required.")]
        [MinLength(6, ErrorMessage = "Password must be at least 6 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm the password.")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Display(Name = "Grant Admin Privileges")]
        public bool IsAdmin { get; set; } = true;
    }

    // ===== Product ViewModels =====

    public class ProductListViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public string? PrimaryImage { get; set; }
        public string? SecondaryImage { get; set; }
        public string? CategoryName { get; set; }
        public bool IsFeatured { get; set; }
        public int Stock { get; set; }
        public decimal Rating { get; set; }
        public bool IsInWishlist { get; set; }
        public string Slug => Name.ToLower().Replace(" ", "-").Replace("/", "-").Replace("--", "-").Trim('-');
        public int DiscountPercentage => OriginalPrice.HasValue && OriginalPrice.Value > Price 
            ? (int)Math.Round((OriginalPrice.Value - Price) / OriginalPrice.Value * 100) 
            : 0;
    }

    public class ProductDetailViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public decimal? OriginalPrice { get; set; }
        public int Stock { get; set; }
        public decimal Rating { get; set; }
        public bool IsInWishlist { get; set; }
        public string? CategoryName { get; set; }
        public string? Fabric { get; set; }
        public string? Color { get; set; }
        public List<string> Images { get; set; } = new();
        public bool IsFeatured { get; set; }
        public string? BaseModelCode { get; set; }
        public string Slug => Name.ToLower().Replace(" ", "-").Replace("/", "-").Replace("--", "-").Trim('-');
        public int DiscountPercentage => OriginalPrice.HasValue && OriginalPrice.Value > Price 
            ? (int)Math.Round((OriginalPrice.Value - Price) / OriginalPrice.Value * 100) 
            : 0;

        // Related Color Variants
        public List<ColorVariantViewModel> ColorVariants { get; set; } = new();

        // Patron Reviews
        public List<ReviewDisplayViewModel> Reviews { get; set; } = new();
    }

    public class ReviewDisplayViewModel
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public int Rating { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public bool IsVerified { get; set; }
    }

    public class ColorVariantViewModel
    {
        public int Id { get; set; }
        public string? ColorName { get; set; }
        public string? PrimaryImage { get; set; }
        public bool IsCurrent { get; set; }
    }

    // ===== Admin ViewModels =====

    public class AdminDashboardViewModel
    {
        public int TotalProducts { get; set; }
        public int TotalOrders { get; set; }
        public int TotalUsers { get; set; }
        public decimal TotalRevenue { get; set; }
        public List<RecentOrderViewModel> RecentOrders { get; set; } = new();

        public DateTime? SelectedDate { get; set; }
        public decimal? DailyRevenue { get; set; }
        public int? DailyOrders { get; set; }

        public List<PerformanceChartPoint> SalesTrend { get; set; } = new();
    }

    public class PerformanceChartPoint
    {
        public string Label { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class RecentOrderViewModel
    {
        public int OrderId { get; set; }
        public string? OrderCode { get; set; }
        public string? UserName { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; }
    }

    public class ProductManageViewModel
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Product Name")]
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Required]
        public decimal Price { get; set; }

        [Display(Name = "Original Price (M.R.P)")]
        public decimal? OriginalPrice { get; set; }

        public string? Fabric { get; set; }
        public string? Color { get; set; }
        public string? Occasion { get; set; }
        public string? Craft { get; set; }
        public string? Region { get; set; }
        public string? Look { get; set; }

        [Required]
        [Display(Name = "Stock Quantity")]
        public int Stock { get; set; }

        [Display(Name = "Featured Product")]
        public bool IsFeatured { get; set; }

        [Range(0, 5, ErrorMessage = "Rating must be between 0 and 5")]
        public decimal Rating { get; set; } = 5.0m;

        [Display(Name = "Base Model Code (for Variant Grouping)")]
        public string? BaseModelCode { get; set; }

        [Required]
        [Display(Name = "Category")]
        public int CategoryId { get; set; }

        [Display(Name = "Product Images")]
        public List<IFormFile>? ImageFiles { get; set; }
        public string? ExistingImageUrl { get; set; }
        
        // Gallery Management
        public List<ProductImageViewModel> ExistingImages { get; set; } = new();
        public int? PrimaryImageId { get; set; }
        public List<int> DeletedImageIds { get; set; } = new();

        // Color Discovery (Admin View)
        public List<ColorVariantViewModel> ColorVariants { get; set; } = new();
    }

    public class ProductImageViewModel
    {
        public int Id { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public bool IsPrimary { get; set; }
    }

    // ===== Checkout ViewModel =====

    public class CheckoutViewModel
    {
        [Required]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Shipping Address")]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        [Display(Name = "PIN Code")]
        public string ZipCode { get; set; } = string.Empty;

        [Required]
        [Phone]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string PaymentMethod { get; set; } = "COD"; // Default to COD

        public List<CartItemDisplayViewModel> CartItems { get; set; } = new();
        public decimal TotalAmount { get; set; }
    }

    public class CartItemDisplayViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public int Stock { get; set; }
        public string? Size { get; set; }
        public decimal LineTotal => Price * Quantity;
    }

    public class AIVirtualStudioViewModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImage { get; set; }
        public string? ResultImage { get; set; }
    }

    // ===== Address Amendment ViewModel =====
    public class AmendOrderAddressViewModel
    {
        public int OrderId { get; set; }

        [Required(ErrorMessage = "Full Name is required for delivery.")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please provide a complete shipping address.")]
        [Display(Name = "Shipping Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = string.Empty;

        [Display(Name = "State")]
        public string? State { get; set; } = string.Empty;

        [Required(ErrorMessage = "PIN Code is essential for logistics.")]
        [Display(Name = "PIN Code")]
        public string ZipCode { get; set; } = string.Empty;

        [Required(ErrorMessage = "A contact number is vital for delivery coordination.")]
        [Phone]
        public string Phone { get; set; } = string.Empty;
    }
}

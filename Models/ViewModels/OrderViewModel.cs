using ASM_FOOD.Models.Entities;
using System.ComponentModel.DataAnnotations;

namespace ASM_FOOD.Models.ViewModels
{
    /// <summary>
    /// View model for checkout process
    /// </summary>
    public class CheckoutViewModel
    {
        [Required(ErrorMessage = "Delivery address is required")]
        [StringLength(300)]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [StringLength(500)]
        [Display(Name = "Notes (Optional)")]
        public string? Notes { get; set; }

        public string PaymentMethod { get; set; } = "COD";

        // Cart for display
        public CartViewModel? Cart { get; set; }
    }

    /// <summary>
    /// View model for displaying order with details
    /// </summary>
    public class OrderViewModel
    {
        public Order Order { get; set; } = null!;
        public List<OrderDetailViewModel> OrderDetails { get; set; } = new List<OrderDetailViewModel>();
    }

    /// <summary>
    /// Order detail with product information
    /// </summary>
    public class OrderDetailViewModel
    {
       public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string? ProductImageUrl { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal SubTotal { get; set; }
    }
}

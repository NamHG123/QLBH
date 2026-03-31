using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASM_FOOD.Models.Entities
{
    /// <summary>
    /// Order status enumeration for tracking order lifecycle
    /// </summary>
    public enum OrderStatus
    {
        [Display(Name = "Pending")]
        Pending,
        
        [Display(Name = "Processing")]
        Processing,
        
        [Display(Name = "Shipped")]
        Shipped,
        
        [Display(Name = "In Delivery")]
        InDelivery,
        
        [Display(Name = "Delivered")]
        Delivered,
        
        [Display(Name = "Cancelled")]
        Cancelled
    }

    /// <summary>
    /// Order entity representing customer orders
    /// </summary>
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Order Date")]
        public DateTime OrderDate { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Total amount is required")]
        [Range(0.01, 10000000, ErrorMessage = "Total must be between $0.01 and $10,000,000")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Total Amount")]
        public decimal TotalAmount { get; set; }

        [Required]
        [StringLength(20)]
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Required(ErrorMessage = "Delivery address is required")]
        [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters")]
        [Display(Name = "Delivery Address")]
        public string DeliveryAddress { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Notes { get; set; }

        [StringLength(50)]
        [Display(Name = "Payment Method")]
        public string PaymentMethod { get; set; } = "COD";

        // VietQR Payment Fields
        [StringLength(100)]
        [Display(Name = "Transaction ID")]
        public string? TransactionId { get; set; }

        [StringLength(500)]
        [Display(Name = "Payment QR Code")]
        public string? PaymentQRCode { get; set; }

        [Display(Name = "Payment Date")]
        public DateTime? PaymentDate { get; set; }

        // Navigation properties
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();
    }
}

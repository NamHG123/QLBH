using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASM_FOOD.Models.Entities
{
    /// <summary>
    /// Combo entity representing special meal deals with multiple products
    /// </summary>
    public class Combo
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ComboId { get; set; }

        [Required(ErrorMessage = "Combo name is required")]
        [StringLength(200, ErrorMessage = "Combo name cannot exceed 200 characters")]
        [Display(Name = "Combo Name")]
        public string Name { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Description cannot exceed 1000 characters")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Discount price is required")]
        [Range(0.01, 1000000, ErrorMessage = "Price must be between $0.01 and $1,000,000")]
        [Column(TypeName = "decimal(18,2)")]
        [DataType(DataType.Currency)]
        [Display(Name = "Discount Price")]
        public decimal DiscountPrice { get; set; }

        [StringLength(200)]
        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Required(ErrorMessage = "Valid from date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Valid From")]
        public DateTime ValidFrom { get; set; }

        [Required(ErrorMessage = "Valid to date is required")]
        [DataType(DataType.Date)]
        [Display(Name = "Valid To")]
        public DateTime ValidTo { get; set; }

        [Display(Name = "Active")]
        public bool IsActive { get; set; } = true;

        // Navigation properties - Many-to-Many with Product through ComboProduct
        public virtual ICollection<ComboProduct> ComboProducts { get; set; } = new List<ComboProduct>();
    }
}

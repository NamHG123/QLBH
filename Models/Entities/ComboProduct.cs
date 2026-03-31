using System.ComponentModel.DataAnnotations;

namespace ASM_FOOD.Models.Entities
{
    /// <summary>
    /// ComboProduct junction table for many-to-many relationship between Combo and Product
    /// Configured with composite primary key in Fluent API
    /// </summary>
    public class ComboProduct
    {
        [Required]
        public int ComboId { get; set; }

        [Required]
        public int ProductId { get; set; }

        [Required(ErrorMessage = "Quantity is required")]
        [Range(1, 100, ErrorMessage = "Quantity must be between 1 and 100")]
        public int Quantity { get; set; }

        // Navigation properties
        public virtual Combo? Combo { get; set; }
        public virtual Product? Product { get; set; }
    }
}

using ASM_FOOD.Models.Entities;

namespace ASM_FOOD.Models.ViewModels
{
    /// <summary>
    /// View model for advanced product search
    /// Supports search by name, price range, category, and theme
    /// </summary>
    public class ProductSearchViewModel
    {
        public string? SearchTerm { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public string? Theme { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 12;

        // Results
        public List<Product> Products { get; set; } = new List<Product>();
        public int TotalCount { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);

        // For dropdown filters
        public List<Category> Categories { get; set; } = new List<Category>();
        public List<string> Themes { get; set; } = new List<string>();
    }
}

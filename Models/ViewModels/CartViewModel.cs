namespace ASM_FOOD.Models.ViewModels
{
    /// <summary>
    /// Shopping cart view model
    /// </summary>
    public class CartViewModel
    {
        public List<CartItemViewModel> Items { get; set; } = new List<CartItemViewModel>();
        public decimal TotalAmount => Items.Sum(item => item.SubTotal);
        public int TotalItems => Items.Sum(item => item.Quantity);
    }
}

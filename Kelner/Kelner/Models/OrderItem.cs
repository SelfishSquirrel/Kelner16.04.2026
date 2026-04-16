namespace Kelner.Models
{
    public class OrderItem
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string MenuItemId { get; set; }
        public string MenuItemName { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public List<Modifier> SelectedModifiers { get; set; } = new();
        public decimal SubTotal => (UnitPrice + SelectedModifiers.Sum(m => m.PriceAdjustment)) * Quantity;
    }
}

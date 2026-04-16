namespace Kelner.Models
{
    public class Modifier
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; }
        public decimal PriceAdjustment { get; set; }
        public string MenuItemId { get; set; }
    }
}

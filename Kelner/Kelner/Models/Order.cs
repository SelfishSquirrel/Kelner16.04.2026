namespace Kelner.Models
{
    public class Order
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int TableNumber { get; set; }
        public string WaiterId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
        public string KitchenNotes { get; set; }
        public OrderStatus Status { get; set; } = OrderStatus.Active;
        public PaymentMethod? PaymentMethod { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? CompletedAt { get; set; }

        public decimal NetTotal => Items.Sum(i => i.SubTotal);
        public decimal VatAmount => NetTotal * 0.08m;
        public decimal GrossTotal => NetTotal + VatAmount;
    }

    public enum OrderStatus
    {
        Active,
        Completed,
        Paid,
        Cancelled
    }

    public enum PaymentMethod
    {
        Cash,
        Card,
        Blik
    }
}

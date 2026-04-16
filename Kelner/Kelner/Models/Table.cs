namespace Kelner.Models
{
    public class Table
    {
        public int Number { get; set; }
        public TableStatus Status { get; set; } = TableStatus.Available;
        public Order CurrentOrder { get; set; }
        public Reservation Reservation { get; set; }
    }

    public enum TableStatus
    {
        Available,
        Occupied,
        Reserved,
        Blocked
    }
}

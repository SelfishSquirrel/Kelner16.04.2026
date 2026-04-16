namespace Kelner.Models
{
    public class Reservation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public int TableNumber { get; set; }
        public DateTime ReservationTime { get; set; }

       
        public string GuestLastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}

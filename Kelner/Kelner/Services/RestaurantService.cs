using Kelner.Models;

namespace Kelner.Services
{
    public class RestaurantService
    {
        private readonly DataService _dataService;
        public List<Table> Tables { get; private set; }
        public List<Order> ActiveOrders { get; private set; }

        public RestaurantService(DataService dataService)
        {
            _dataService = dataService;
            InitializeTables();
            LoadActiveOrders();
        }

        private void InitializeTables()
        {
            Tables = new();
            for (int i = 1; i <= 9; i++)
            {
                Tables.Add(new Table { Number = i });
            }
        }

        private void LoadActiveOrders()
        {
            ActiveOrders = _dataService.GetAllOrders()
                .Where(o => o.Status == OrderStatus.Active || o.Status == OrderStatus.Completed)
                .ToList();

            foreach (var table in Tables)
            {
                var order = ActiveOrders.FirstOrDefault(o => o.TableNumber == table.Number);
                if (order != null)
                {
                    table.CurrentOrder = order;
                    table.Status = TableStatus.Occupied;
                }
            }
        }

        public Order CreateOrder(int tableNumber, string waiterId)
        {
            var order = new Order
            {
                TableNumber = tableNumber,
                WaiterId = waiterId
            };

            _dataService.SaveOrder(order);
            ActiveOrders.Add(order);

            var table = Tables.FirstOrDefault(t => t.Number == tableNumber);
            if (table != null)
            {
                table.CurrentOrder = order;
                table.Status = TableStatus.Occupied;
            }

            return order;
        }

        public void SaveOrder(Order order)
        {
            _dataService.SaveOrder(order);
        }

        public void CompleteOrder(Order order)
        {
            order.Status = OrderStatus.Completed;
            _dataService.SaveOrder(order);
        }

        public void PayOrder(Order order, PaymentMethod paymentMethod)
        {
            order.PaymentMethod = paymentMethod;
            order.Status = OrderStatus.Paid;
            order.CompletedAt = DateTime.Now;
            _dataService.SaveOrder(order);

            var table = Tables.FirstOrDefault(t => t.Number == order.TableNumber);
            if (table != null)
            {
                table.Status = TableStatus.Available;
                table.CurrentOrder = null;
                table.Reservation = null;
            }

            ActiveOrders.Remove(order);
        }

        public Reservation CreateReservation(int tableNumber, DateTime reservationTime, string guestLastName)
        {
            var reservation = new Reservation
            {
                TableNumber = tableNumber,
                ReservationTime = reservationTime,
                GuestLastName = guestLastName
            };

            _dataService.SaveReservation(reservation);

            var table = Tables.FirstOrDefault(t => t.Number == tableNumber);
            if (table != null)
            {
                table.Reservation = reservation;
                table.Status = TableStatus.Reserved;
            }

            return reservation;
        }

        public decimal GetDailyTotal(DateTime date)
        {
            return _dataService.GetOrdersByDate(date)
                .Where(o => o.Status == OrderStatus.Paid)
                .Sum(o => o.GrossTotal);
        }

        public List<Order> GetDailyOrders(DateTime date)
        {
            return _dataService.GetOrdersByDate(date);
        }
    }
}

using Kelner.Models;
using Kelner.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Kelner.ViewModels
{
    public class OrderViewModel : ViewModelBase
    {
        private readonly RestaurantService _restaurantService;
        private readonly DataService _dataService;
        private Order _currentOrder;
        private ObservableCollection<MenuItemViewModel> _menuItems;
        private ObservableCollection<OrderItemViewModel> _orderItems;
        private string _selectedCategory = "Appetizers";
        private decimal _netTotal;
        private decimal _vatAmount;
        private decimal _grossTotal;
        private string _kitchenNotes;

        public event Action Complete;

        public Order CurrentOrder
        {
            get => _currentOrder;
            set => SetProperty(ref _currentOrder, value);
        }

        public ObservableCollection<MenuItemViewModel> MenuItems
        {
            get => _menuItems;
            set => SetProperty(ref _menuItems, value);
        }

        public ObservableCollection<OrderItemViewModel> OrderItems
        {
            get => _orderItems;
            set => SetProperty(ref _orderItems, value);
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set
            {
                if (SetProperty(ref _selectedCategory, value))
                {
                    FilterMenuItems();
                }
            }
        }

        public decimal NetTotal
        {
            get => _netTotal;
            set => SetProperty(ref _netTotal, value);
        }

        public decimal VatAmount
        {
            get => _vatAmount;
            set => SetProperty(ref _vatAmount, value);
        }

        public decimal GrossTotal
        {
            get => _grossTotal;
            set => SetProperty(ref _grossTotal, value);
        }

        public string KitchenNotes
        {
            get => _kitchenNotes;
            set => SetProperty(ref _kitchenNotes, value);
        }

        public ICommand PayCommand { get; }
        public ICommand CompleteCommand { get; }
        public ICommand CancelCommand { get; }

        public OrderViewModel(RestaurantService restaurantService, DataService dataService)
        {
            _restaurantService = restaurantService;
            _dataService = dataService;
            MenuItems = new ObservableCollection<MenuItemViewModel>();
            OrderItems = new ObservableCollection<OrderItemViewModel>();
            PayCommand = new RelayCommand(_ => ExecutePay(), _ => _currentOrder != null && _currentOrder.Items.Count > 0);
            CompleteCommand = new RelayCommand(_ => ExecuteComplete());
            CancelCommand = new RelayCommand(_ => Complete?.Invoke());
            LoadMenuItems();
        }

        private void LoadMenuItems()
        {
            var items = _dataService.GetAllMenuItems().Where(m => m.IsAvailable).ToList();
            foreach (var item in items)
            {
                MenuItems.Add(new MenuItemViewModel(item, this));
            }
            FilterMenuItems();
        }

        private void FilterMenuItems()
        {
            var filtered = MenuItems.Where(m => m.MenuItem.Category == SelectedCategory).ToList();
            MenuItems.Clear();
            foreach (var item in filtered)
            {
                MenuItems.Add(item);
            }
        }

        public void AddItemToOrder(MenuItem menuItem)
        {
            var existing = _currentOrder.Items.FirstOrDefault(i => i.MenuItemId == menuItem.Id);
            if (existing != null)
            {
                existing.Quantity++;
            }
            else
            {
                var orderItem = new OrderItem
                {
                    MenuItemId = menuItem.Id,
                    MenuItemName = menuItem.Name,
                    Quantity = 1,
                    UnitPrice = menuItem.Price
                };
                _currentOrder.Items.Add(orderItem);
                OrderItems.Add(new OrderItemViewModel(orderItem));
            }

            UpdateTotals();
        }

        public void RemoveItemFromOrder(OrderItem item)
        {
            _currentOrder.Items.Remove(item);
            var viewModelItem = OrderItems.FirstOrDefault(oi => oi.OrderItem.Id == item.Id);
            if (viewModelItem != null)
            {
                OrderItems.Remove(viewModelItem);
            }
            UpdateTotals();
        }

        private void UpdateTotals()
        {
            NetTotal = _currentOrder.NetTotal;
            VatAmount = _currentOrder.VatAmount;
            GrossTotal = _currentOrder.GrossTotal;
        }

        private void ExecutePay()
        {
            _restaurantService.CompleteOrder(_currentOrder);
            _currentOrder.KitchenNotes = KitchenNotes;
            Complete?.Invoke();
        }

        private void ExecuteComplete()
        {
            _restaurantService.SaveOrder(_currentOrder);
            Complete?.Invoke();
        }

        public void InitializeOrder(Order order)
        {
            CurrentOrder = order;
            OrderItems.Clear();
            foreach (var item in order.Items)
            {
                OrderItems.Add(new OrderItemViewModel(item));
            }
            UpdateTotals();
        }
    }

    public class MenuItemViewModel : ViewModelBase
    {
        private readonly MenuItem _menuItem;
        private readonly OrderViewModel _parent;

        public MenuItem MenuItem => _menuItem;

        public ICommand SelectCommand { get; }

        public MenuItemViewModel(MenuItem menuItem, OrderViewModel parent)
        {
            _menuItem = menuItem;
            _parent = parent;
            SelectCommand = new RelayCommand(_ => _parent.AddItemToOrder(_menuItem));
        }
    }

    public class OrderItemViewModel : ViewModelBase
    {
        private readonly OrderItem _orderItem;

        public OrderItem OrderItem => _orderItem;
        public string Name => _orderItem.MenuItemName;
        public int Quantity => _orderItem.Quantity;
        public decimal UnitPrice => _orderItem.UnitPrice;
        public decimal SubTotal => _orderItem.SubTotal;

        public OrderItemViewModel(OrderItem orderItem)
        {
            _orderItem = orderItem;
        }
    }
}

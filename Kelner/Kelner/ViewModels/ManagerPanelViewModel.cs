using Kelner.Models;
using Kelner.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Kelner.ViewModels
{
    public class ManagerPanelViewModel : ViewModelBase
    {
        private readonly DataService _dataService;
        private readonly RestaurantService _restaurantService;
        private readonly ReportService _reportService;
        private readonly AuthenticationService _authService;
        private DateTime _selectedDate = DateTime.Today;
        private decimal _dailyTotal;
        private ObservableCollection<OrderViewModel> _dailyOrders;
        private ObservableCollection<User> _users;
        private string _newItemName;
        private string _newItemCategory = "Appetizers";
        private decimal _newItemPrice;

        public event Action Logout;

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                if (SetProperty(ref _selectedDate, value))
                {
                    LoadDailyReport();
                }
            }
        }

        public decimal DailyTotal
        {
            get => _dailyTotal;
            set => SetProperty(ref _dailyTotal, value);
        }

        public ObservableCollection<OrderViewModel> DailyOrders
        {
            get => _dailyOrders;
            set => SetProperty(ref _dailyOrders, value);
        }

        public ObservableCollection<User> Users
        {
            get => _users;
            set => SetProperty(ref _users, value);
        }

        public string NewItemName
        {
            get => _newItemName;
            set => SetProperty(ref _newItemName, value);
        }

        public string NewItemCategory
        {
            get => _newItemCategory;
            set => SetProperty(ref _newItemCategory, value);
        }

        public decimal NewItemPrice
        {
            get => _newItemPrice;
            set => SetProperty(ref _newItemPrice, value);
        }

        public ICommand LogoutCommand { get; }
        public ICommand ExportReportCommand { get; }
        public ICommand AddMenuItemCommand { get; }
        public ICommand RefreshCommand { get; }

        public ManagerPanelViewModel(DataService dataService, RestaurantService restaurantService, ReportService reportService, AuthenticationService authService)
        {
            _dataService = dataService;
            _restaurantService = restaurantService;
            _reportService = reportService;
            _authService = authService;

            DailyOrders = new ObservableCollection<OrderViewModel>();
            Users = new ObservableCollection<User>();

            LogoutCommand = new RelayCommand(_ => ExecuteLogout());
            ExportReportCommand = new RelayCommand(_ => ExecuteExportReport());
            AddMenuItemCommand = new RelayCommand(_ => ExecuteAddMenuItem(), _ => !string.IsNullOrEmpty(NewItemName) && NewItemPrice > 0);
            RefreshCommand = new RelayCommand(_ => LoadData());

            LoadData();
        }

        private void LoadData()
        {
            LoadUsers();
            LoadDailyReport();
        }

        private void LoadUsers()
        {
            Users.Clear();
            var users = _dataService.GetAllUsers();
            foreach (var user in users)
            {
                Users.Add(user);
            }
        }

        private void LoadDailyReport()
        {
            DailyOrders.Clear();
            var orders = _restaurantService.GetDailyOrders(SelectedDate)
                .Where(o => o.Status == OrderStatus.Paid)
                .ToList();

            DailyTotal = orders.Sum(o => o.GrossTotal);

            foreach (var order in orders)
            {
                var vm = new OrderViewModel(_restaurantService, _dataService);
                vm.InitializeOrder(order);
                DailyOrders.Add(vm);
            }
        }

        private void ExecuteExportReport()
        {
            try
            {
                _reportService.ExportDailyReportCsv(SelectedDate);
            }
            catch (Exception ex)
            {
            }
        }

        private void ExecuteAddMenuItem()
        {
            if (string.IsNullOrEmpty(NewItemName) || NewItemPrice <= 0)
                return;

            var menuItem = new MenuItem
            {
                Name = NewItemName,
                Category = NewItemCategory,
                Price = NewItemPrice,
                IsAvailable = true
            };

            _dataService.SaveMenuItem(menuItem);
            ClearNewItemFields();
        }

        private void ClearNewItemFields()
        {
            NewItemName = "";
            NewItemPrice = 0;
            NewItemCategory = "Appetizers";
        }

        private void ExecuteLogout()
        {
            _authService.Logout();
            Logout?.Invoke();
        }
    }
}

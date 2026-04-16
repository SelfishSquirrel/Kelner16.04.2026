using Kelner.Models;
using Kelner.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;
using System.Windows.Media;

namespace Kelner.ViewModels
{
    public class RestaurantFloorViewModel : ViewModelBase
    {
        private readonly RestaurantService _restaurantService;
        private readonly AuthenticationService _authService;
        private Table _selectedTable;
        private ObservableCollection<TableViewModel> _tableViewModels;

        public event Action NavigateToOrder;
        public event Action<Table> ShowReservationDialog;
        public event Action Logout;

        public ObservableCollection<TableViewModel> Tables
        {
            get => _tableViewModels;
            set => SetProperty(ref _tableViewModels, value);
        }

        public Table SelectedTable
        {
            get => _selectedTable;
            set => SetProperty(ref _selectedTable, value);
        }

        public ICommand LogoutCommand { get; }

        public RestaurantFloorViewModel(RestaurantService restaurantService, AuthenticationService authService)
        {
            _restaurantService = restaurantService;
            _authService = authService;
            LogoutCommand = new RelayCommand(_ => ExecuteLogout());
            InitializeTables();
        }

        private void InitializeTables()
        {
            Tables = new ObservableCollection<TableViewModel>();
            foreach (var table in _restaurantService.Tables)
            {
                var tableVm = new TableViewModel(table, this);
                Tables.Add(tableVm);
            }
        }

        public void OnTableLeftClick(Table table)
        {
            if (table.Status == TableStatus.Available)
            {
                var order = _restaurantService.CreateOrder(table.Number, _authService.CurrentUser.Id);
                SelectedTable = table;
                NavigateToOrder?.Invoke();
            }
        }

        public void OnTableRightClick(Table table)
        {
            if (table.Status == TableStatus.Available)
            {
                ShowReservationDialog?.Invoke(table);
            }
        }

        private void ExecuteLogout()
        {
            _authService.Logout();
            Logout?.Invoke();
        }
    }

    public class TableViewModel : ViewModelBase
    {
        private readonly Table _table;
        private readonly RestaurantFloorViewModel _parent;

        public Table Table => _table;
        public int Number => _table.Number;
        public TableStatus Status => _table.Status;

        public Brush StatusColor
        {
            get => _table.Status switch
            {
                TableStatus.Available => Brushes.LimeGreen,
                TableStatus.Occupied => Brushes.Red,
                TableStatus.Reserved => Brushes.Orange,
                TableStatus.Blocked => Brushes.Gray,
                _ => Brushes.LightGray
            };
        }

        public ICommand LeftClickCommand { get; }
        public ICommand RightClickCommand { get; }

        public TableViewModel(Table table, RestaurantFloorViewModel parent)
        {
            _table = table;
            _parent = parent;
            LeftClickCommand = new RelayCommand(_ => _parent.OnTableLeftClick(_table));
            RightClickCommand = new RelayCommand(_ => _parent.OnTableRightClick(_table));
        }
    }
}

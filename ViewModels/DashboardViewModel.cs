using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using SataStockManagement.Models;

namespace SataStockManagement.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<MenuItem> MenuItems { get; set; }
        public ICommand MenuItemClickCommand { get; set; }
        public ObservableCollection<Stock> Stocks { get; set; }
        public ObservableCollection<StockIn> StockIns { get; set; }
        public ObservableCollection<StockOut> StockOuts { get; set; }
        public ObservableCollection<User> Users { get; set; }
        public ObservableCollection<Location> Locations { get; set; }
        public ObservableCollection<Product> Products { get; set; }
        public ObservableCollection<DeliveryOrder> DeliveryOrders { get; set; }

        private string _currentPageTitle;
        public string CurrentPageTitle
        {
            get { return _currentPageTitle; }
            set { SetProperty(ref _currentPageTitle, value); }
        }

        private bool _isLoadingStocks;
        public bool IsLoadingStocks
        {
            get { return _isLoadingStocks; }
            set { SetProperty(ref _isLoadingStocks, value); }
        }

        private bool _isLoadingStockIns;
        public bool IsLoadingStockIns
        {
            get { return _isLoadingStockIns; }
            set { SetProperty(ref _isLoadingStockIns, value); }
        }

        private bool _isLoadingStockOuts;
        public bool IsLoadingStockOuts
        {
            get { return _isLoadingStockOuts; }
            set { SetProperty(ref _isLoadingStockOuts, value); }
        }

        private bool _isLoadingUsers;
        public bool IsLoadingUsers
        {
            get { return _isLoadingUsers; }
            set { SetProperty(ref _isLoadingUsers, value); }
        }

        private bool _isLoadingLocations;
        public bool IsLoadingLocations
        {
            get { return _isLoadingLocations; }
            set { SetProperty(ref _isLoadingLocations, value); }
        }

        private bool _isLoadingProducts;
        public bool IsLoadingProducts
        {
            get { return _isLoadingProducts; }
            set { SetProperty(ref _isLoadingProducts, value); }
        }

        private bool _isLoadingDeliveryOrders;
        public bool IsLoadingDeliveryOrders
        {
            get { return _isLoadingDeliveryOrders; }
            set { SetProperty(ref _isLoadingDeliveryOrders, value); }
        }

        private object _currentView;
        public object CurrentView
        {
            get { return _currentView; }
            set { SetProperty(ref _currentView, value); }
        }

        private readonly ApiService _apiService;
        private MenuItem _selectedMenuItem;

        public DashboardViewModel()
        {
            MenuItems = new ObservableCollection<MenuItem>();
            Stocks = new ObservableCollection<Stock>();
            StockIns = new ObservableCollection<StockIn>();
            StockOuts = new ObservableCollection<StockOut>();
            Users = new ObservableCollection<User>();
            Locations = new ObservableCollection<Location>();
            Products = new ObservableCollection<Product>();
            DeliveryOrders = new ObservableCollection<DeliveryOrder>();
            _apiService = new ApiService();
            CurrentPageTitle = "Quản lý kho";
            IsLoadingStocks = false;
            IsLoadingStockIns = false;
            IsLoadingStockOuts = false;
            IsLoadingUsers = false;
            IsLoadingLocations = false;
            IsLoadingProducts = false;
            IsLoadingDeliveryOrders = false;

            MenuItemClickCommand = new RelayCommand(async param => await OnMenuItemClickedAsync(param as MenuItem));

            InitializeMenu();
            SelectDefaultMenu();
        }

        private void InitializeMenu()
        {
            MenuItems.Add(new MenuItem
            {
                Name = "Quản lý kho",
                Icon = "📦",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            MenuItems.Add(new MenuItem
            {
                Name = "Lịch sử nhập kho",
                Icon = "📥",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            MenuItems.Add(new MenuItem
            {
                Name = "Lịch sử xuất kho",
                Icon = "📤",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            MenuItems.Add(new MenuItem
            {
                Name = "Phiếu nhập",
                Icon = "📋",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            var masterMenu = new MenuItem
            {
                Name = "Master",
                Icon = "⚙️",
                HasSubMenu = true,
                IsExpanded = false,
                IsSelected = false
            };

            masterMenu.SubMenus.Add(new MenuItem
            {
                Name = "Quản lí tài khoản",
                Icon = "👤",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            masterMenu.SubMenus.Add(new MenuItem
            {
                Name = "Quản lí vị trí",
                Icon = "📍",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            masterMenu.SubMenus.Add(new MenuItem
            {
                Name = "Quản lí sản phẩm",
                Icon = "🏷️",
                Command = MenuItemClickCommand,
                HasSubMenu = false,
                IsSelected = false
            });

            MenuItems.Add(masterMenu);
        }

        private void SelectDefaultMenu()
        {
            MenuItem defaultItem = null;
            foreach (var mi in MenuItems)
            {
                if (mi.Name == "Quản lý kho")
                {
                    defaultItem = mi;
                    break;
                }

                foreach (var sub in mi.SubMenus)
                {
                    if (sub.Name == "Quản lý kho")
                    {
                        defaultItem = sub;
                        break;
                    }
                }

                if (defaultItem != null)
                {
                    break;
                }
            }

            if (defaultItem != null)
            {
                defaultItem.IsSelected = true;

                if (defaultItem.Command != null && defaultItem.Command.CanExecute(defaultItem))
                {
                    defaultItem.Command.Execute(defaultItem);
                }
            }
        }

        private async Task OnMenuItemClickedAsync(MenuItem item)
        {
            if (item == null)
            {
                return;
            }

            _selectedMenuItem = item;
            CurrentPageTitle = item.Name;

            if (item.Name == "Quản lý kho")
            {
                await LoadStocksAsync();
                CurrentView = new Views.StocksView { DataContext = this };
            }
            else if (item.Name == "Lịch sử nhập kho")
            {
                await LoadStockInsAsync();
                CurrentView = new Views.StockInsView { DataContext = this };
            }
            else if (item.Name == "Lịch sử xuất kho")
            {
                await LoadStockOutsAsync();
                CurrentView = new Views.StockOutsView { DataContext = this };
            }
            else if (item.Name == "Phiếu nhập")
            {
                await LoadDeliveryOrdersAsync();
                CurrentView = new Views.DeliveryOrdersView { DataContext = this };
            }
            else if (item.Name == "Quản lí tài khoản")
            {
                await LoadUsersAsync();
                CurrentView = new Views.UsersView { DataContext = this };
            }
            else if (item.Name == "Quản lí vị trí")
            {
                await LoadLocationsAsync();
                CurrentView = new Views.LocationsView { DataContext = this };
            }
            else if (item.Name == "Quản lí sản phẩm")
            {
                await LoadProductsAsync();
                CurrentView = new Views.ProductsView { DataContext = this };
            }
            else
            {
                CurrentView = null;
            }
        }

        private async Task LoadStocksAsync()
        {
            try
            {
                IsLoadingStocks = true;
                var response = await _apiService.GetStocksAsync();
                Stocks.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var s in response.Data)
                    {
                        Stocks.Add(s);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingStocks = false;
            }
        }

        private async Task LoadStockInsAsync()
        {
            try
            {
                IsLoadingStockIns = true;
                var response = await _apiService.GetStockInsAsync();
                StockIns.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var si in response.Data)
                    {
                        StockIns.Add(si);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingStockIns = false;
            }
        }

        private async Task LoadStockOutsAsync()
        {
            try
            {
                IsLoadingStockOuts = true;
                var response = await _apiService.GetStockOutsAsync();
                StockOuts.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var so in response.Data)
                    {
                        StockOuts.Add(so);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingStockOuts = false;
            }
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                IsLoadingUsers = true;
                var response = await _apiService.GetUsersAsync();
                Users.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var u in response.Data)
                    {
                        Users.Add(u);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingUsers = false;
            }
        }

        // Public method to refresh users list (called from UsersView)
        public async Task RefreshUsersAsync()
        {
            await LoadUsersAsync();
        }

        public async Task RefreshLocationsAsync()
        {
            await LoadLocationsAsync();
        }

        public async Task RefreshProductsAsync()
        {
            await LoadProductsAsync();
        }

        public async Task RefreshDeliveryOrdersAsync()
        {
            await LoadDeliveryOrdersAsync();
        }

        private async Task LoadLocationsAsync()
        {
            try
            {
                IsLoadingLocations = true;
                var response = await _apiService.GetLocationsAsync();
                Locations.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var location in response.Data)
                    {
                        Locations.Add(location);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingLocations = false;
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                IsLoadingProducts = true;
                var response = await _apiService.GetProductsAsync();
                Products.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var product in response.Data)
                    {
                        Products.Add(product);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingProducts = false;
            }
        }

        private async Task LoadDeliveryOrdersAsync()
        {
            try
            {
                IsLoadingDeliveryOrders = true;
                var response = await _apiService.GetDeliveryOrdersAsync();
                DeliveryOrders.Clear();

                if (response != null && response.Success && response.Data != null)
                {
                    foreach (var deliveryOrder in response.Data)
                    {
                        DeliveryOrders.Add(deliveryOrder);
                    }
                }
            }
            catch
            {
            }
            finally
            {
                IsLoadingDeliveryOrders = false;
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (!Equals(field, value))
            {
                field = value;
                OnPropertyChanged(propertyName);
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
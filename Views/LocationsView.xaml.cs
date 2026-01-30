using SataStockManagement.Models;
using SataStockManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SataStockManagement.Views
{
    public partial class LocationsView : UserControl
    {
        public LocationsView()
        {
            InitializeComponent();
        }

        private void LocationsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelected = LocationsDataGrid.SelectedItem != null;

            EditButton.IsEnabled = hasSelected;
            DeleteButton.IsEnabled = hasSelected;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Open Add Location Dialog
            var dialog = new AddLocationDialog();
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If location was added successfully, reload the locations list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload locations
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshLocationsAsync();
                }
            }
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // Get selected location
            var selectedLocation = LocationsDataGrid.SelectedItem as Location;
            
            if (selectedLocation == null)
            {
                MessageBox.Show("Vui lòng chọn một vị trí để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Open Edit Location Dialog
            var dialog = new EditLocationDialog(selectedLocation);
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If location was updated successfully, reload the locations list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload locations
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshLocationsAsync();
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedLocation = LocationsDataGrid.SelectedItem as Location;

            if (selectedLocation == null)
            {
                MessageBox.Show("Vui lòng chọn vị trí để xóa.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa vị trí \"{selectedLocation.LocationName}\"?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            var apiService = new ApiService();
            var result = await apiService.DeleteLocationAsync(selectedLocation.LocationId);

            if (result.Success)
            {
                MessageBox.Show(result.Message, "Thành công");

                if (DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshLocationsAsync();
                }
            }
            else
            {
                MessageBox.Show(result.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

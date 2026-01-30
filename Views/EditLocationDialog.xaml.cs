using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models;

namespace SataStockManagement.Views
{
    public partial class EditLocationDialog : Window
    {
        private readonly ApiService _apiService;
        private readonly Location _location;
        public bool IsSuccess { get; private set; }

        public EditLocationDialog(Location location)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _location = location;
            IsSuccess = false;
            
            LoadLocationData();
        }

        private void LoadLocationData()
        {
            // Display location code info
            LocationCodeInfoTextBlock.Text = $"Mã vị trí: {_location.LocationCode}";
            
            // Load existing data
            LocationNameTextBox.Text = _location.LocationName;
            IsActiveCheckBox.IsChecked = _location.IsActive;
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LocationNameTextBox.Text))
            {
                ShowError("Vui lòng nhập tên vị trí");
                return;
            }

            // Create request with LocationCode from the original location
            var request = new UpdateLocationRequest
            {
                LocationCode = _location.LocationCode,
                LocationName = LocationNameTextBox.Text.Trim(),
                IsActive = IsActiveCheckBox.IsChecked ?? false
            };

            // Disable button while processing
            var updateButton = (Button)sender;
            updateButton.IsEnabled = false;
            updateButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.UpdateLocationAsync(_location.LocationId, request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Cập nhật vị trí thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi cập nhật vị trí");
                }
            }
            catch (System.Exception ex)
            {
                ShowError($"Lỗi: {ex.Message}");
            }
            finally
            {
                updateButton.IsEnabled = true;
                updateButton.Content = "Cập nhật";
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void ShowError(string message)
        {
            ErrorMessageTextBlock.Text = message;
            ErrorMessageTextBlock.Visibility = Visibility.Visible;
        }
    }
}

using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models;

namespace SataStockManagement.Views
{
    public partial class AddLocationDialog : Window
    {
        private readonly ApiService _apiService;
        public bool IsSuccess { get; private set; }

        public AddLocationDialog()
        {
            InitializeComponent();
            _apiService = new ApiService();
            IsSuccess = false;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(LocationCodeTextBox.Text))
            {
                ShowError("Vui lòng nhập mã vị trí");
                return;
            }

            if (string.IsNullOrWhiteSpace(LocationNameTextBox.Text))
            {
                ShowError("Vui lòng nhập tên vị trí");
                return;
            }

            // Create request
            var request = new CreateLocationRequest
            {
                LocationCode = LocationCodeTextBox.Text.Trim(),
                LocationName = LocationNameTextBox.Text.Trim()
            };

            // Disable button while processing
            var addButton = (Button)sender;
            addButton.IsEnabled = false;
            addButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.CreateLocationAsync(request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Thêm vị trí thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi thêm vị trí");
                }
            }
            catch (System.Exception ex)
            {
                ShowError($"Lỗi: {ex.Message}");
            }
            finally
            {
                addButton.IsEnabled = true;
                addButton.Content = "Thêm mới";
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

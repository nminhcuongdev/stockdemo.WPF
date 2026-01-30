using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models.Request;

namespace SataStockManagement.Views
{
    public partial class AddProductDialog : Window
    {
        private readonly ApiService _apiService;
        public bool IsSuccess { get; private set; }

        public AddProductDialog()
        {
            InitializeComponent();
            _apiService = new ApiService();
            IsSuccess = false;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(ProductCodeTextBox.Text))
            {
                ShowError("Vui lòng nhập mã sản phẩm");
                return;
            }

            if (string.IsNullOrWhiteSpace(ProductNameTextBox.Text))
            {
                ShowError("Vui lòng nhập tên sản phẩm");
                return;
            }

            if (string.IsNullOrWhiteSpace(UnitTextBox.Text))
            {
                ShowError("Vui lòng nhập đơn vị");
                return;
            }

            // Create request
            var request = new CreateProductRequest
            {
                ProductCode = ProductCodeTextBox.Text.Trim(),
                ProductName = ProductNameTextBox.Text.Trim(),
                Description = DescriptionTextBox.Text.Trim(),
                Unit = UnitTextBox.Text.Trim()
            };

            // Disable button while processing
            var addButton = (Button)sender;
            addButton.IsEnabled = false;
            addButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.CreateProductAsync(request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi thêm sản phẩm");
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

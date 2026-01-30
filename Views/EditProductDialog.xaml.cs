using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models;
using SataStockManagement.Models.Request;

namespace SataStockManagement.Views
{
    public partial class EditProductDialog : Window
    {
        private readonly ApiService _apiService;
        private readonly Product _product;
        public bool IsSuccess { get; private set; }

        public EditProductDialog(Product product)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _product = product;
            IsSuccess = false;
            
            LoadProductData();
        }

        private void LoadProductData()
        {
            // Display product code info
            ProductCodeInfoTextBlock.Text = $"Mã sản phẩm: {_product.ProductCode}";
            
            // Load existing data
            ProductNameTextBox.Text = _product.ProductName;
            DescriptionTextBox.Text = _product.Description;
            UnitTextBox.Text = _product.Unit;
            IsActiveCheckBox.IsChecked = _product.IsActive;
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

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

            // Create request with ProductCode from the original product
            var request = new UpdateProductRequest
            {
                ProductCode = _product.ProductCode,
                ProductName = ProductNameTextBox.Text.Trim(),
                Description = DescriptionTextBox.Text.Trim(),
                Unit = UnitTextBox.Text.Trim(),
                IsActive = IsActiveCheckBox.IsChecked ?? false
            };

            // Disable button while processing
            var updateButton = (Button)sender;
            updateButton.IsEnabled = false;
            updateButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.UpdateProductAsync(_product.ProductId, request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Cập nhật sản phẩm thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi cập nhật sản phẩm");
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

using SataStockManagement.Models;
using SataStockManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SataStockManagement.Views
{
    public partial class ProductsView : UserControl
    {
        public ProductsView()
        {
            InitializeComponent();
        }

        private void ProductsDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelected = ProductsDataGrid.SelectedItem != null;

            EditButton.IsEnabled = hasSelected;
            DeleteButton.IsEnabled = hasSelected;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Open Add Product Dialog
            var dialog = new AddProductDialog();
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If product was added successfully, reload the products list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload products
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshProductsAsync();
                }
            }
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // Get selected product
            var selectedProduct = ProductsDataGrid.SelectedItem as Product;
            
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn một sản phẩm để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Open Edit Product Dialog
            var dialog = new EditProductDialog(selectedProduct);
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If product was updated successfully, reload the products list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload products
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshProductsAsync();
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedProduct = ProductsDataGrid.SelectedItem as Product;

            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa sản phẩm \"{selectedProduct.ProductName}\"?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            var apiService = new ApiService();
            var result = await apiService.DeleteProductAsync(selectedProduct.ProductId);

            if (result.Success)
            {
                MessageBox.Show(result.Message, "Thành công");

                if (DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshProductsAsync();
                }
            }
            else
            {
                MessageBox.Show(result.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}

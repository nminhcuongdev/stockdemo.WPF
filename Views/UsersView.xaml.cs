using SataStockManagement.Models;
using SataStockManagement.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace SataStockManagement.Views
{
    public partial class UsersView : UserControl
    {
        public UsersView()
        {
            InitializeComponent();
        }

        private void UsersDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            bool hasSelected = UsersDataGrid.SelectedItem != null;

            EditButton.IsEnabled = hasSelected;
            DeleteButton.IsEnabled = hasSelected;
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Open Add User Dialog
            var dialog = new AddUserDialog();
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If user was added successfully, reload the users list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload users
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshUsersAsync();
                }
            }
        }

        private async void EditButton_Click(object sender, RoutedEventArgs e)
        {
            // Get selected user
            var selectedUser = UsersDataGrid.SelectedItem as User;
            
            if (selectedUser == null)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Open Edit User Dialog
            var dialog = new EditUserDialog(selectedUser);
            dialog.Owner = Window.GetWindow(this);
            
            var result = dialog.ShowDialog();
            
            // If user was updated successfully, reload the users list
            if (result == true && dialog.IsSuccess)
            {
                // Get the ViewModel and reload users
                if (this.DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshUsersAsync();
                }
            }
        }

        private async void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedUser = UsersDataGrid.SelectedItem as User;

            if (selectedUser == null)
            {
                MessageBox.Show("Vui lòng chọn user để xóa.");
                return;
            }

            var confirm = MessageBox.Show(
                $"Bạn có chắc muốn xóa user \"{selectedUser.Username}\"?",
                "Xác nhận xóa",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirm != MessageBoxResult.Yes)
                return;

            var apiService = new ApiService();
            var result = await apiService.DeleteUserAsync(selectedUser.UserId);

            if (result.Success)
            {
                MessageBox.Show(result.Message, "Thành công");

                if (DataContext is DashboardViewModel viewModel)
                {
                    await viewModel.RefreshUsersAsync();
                }
            }
            else
            {
                MessageBox.Show(result.Message, "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}

using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models;

namespace SataStockManagement.Views
{
    public partial class EditUserDialog : Window
    {
        private readonly ApiService _apiService;
        private readonly User _user;
        public bool IsSuccess { get; private set; }

        public EditUserDialog(User user)
        {
            InitializeComponent();
            _apiService = new ApiService();
            _user = user;
            IsSuccess = false;
            
            LoadUserData();
        }

        private void LoadUserData()
        {
            // Display username info
            UsernameInfoTextBlock.Text = $"Tên đăng nhập: {_user.Username}";
            
            // Load existing data
            FullNameTextBox.Text = _user.FullName;
            IsActiveCheckBox.IsChecked = _user.IsActive;
            
            // Set role in ComboBox
            foreach (ComboBoxItem item in RoleComboBox.Items)
            {
                if (item.Content.ToString() == _user.Role)
                {
                    RoleComboBox.SelectedItem = item;
                    break;
                }
            }
        }

        private async void UpdateButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                ShowError("Vui lòng nhập họ tên");
                return;
            }

            if (RoleComboBox.SelectedItem == null)
            {
                ShowError("Vui lòng chọn chức vụ");
                return;
            }

            // Create request
            var request = new UpdateUserRequest
            {
                FullName = FullNameTextBox.Text.Trim(),
                Role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString(),
                IsActive = IsActiveCheckBox.IsChecked ?? false
            };

            // Disable button while processing
            var updateButton = (Button)sender;
            updateButton.IsEnabled = false;
            updateButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.UpdateUserAsync(_user.UserId, request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Cập nhật tài khoản thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi cập nhật tài khoản");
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

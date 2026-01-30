using System.Windows;
using System.Windows.Controls;
using SataStockManagement.Models;

namespace SataStockManagement.Views
{
    public partial class AddUserDialog : Window
    {
        private readonly ApiService _apiService;
        private bool _isPasswordVisible = false;
        public bool IsSuccess { get; private set; }

        public AddUserDialog()
        {
            InitializeComponent();
            _apiService = new ApiService();
            IsSuccess = false;
        }

        private void TogglePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                // Show password
                PasswordVisibleTextBox.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordVisibleTextBox.Visibility = Visibility.Visible;
                TogglePasswordButton.Content = "🙈";
            }
            else
            {
                // Hide password
                PasswordBox.Password = PasswordVisibleTextBox.Text;
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisibleTextBox.Visibility = Visibility.Collapsed;
                TogglePasswordButton.Content = "👁️";
            }
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Validate input
            ErrorMessageTextBlock.Visibility = Visibility.Collapsed;

            if (string.IsNullOrWhiteSpace(UsernameTextBox.Text))
            {
                ShowError("Vui lòng nhập tên đăng nhập");
                return;
            }

            // Get password from visible or hidden field
            string password = _isPasswordVisible ? PasswordVisibleTextBox.Text : PasswordBox.Password;

            if (string.IsNullOrWhiteSpace(password))
            {
                ShowError("Vui lòng nhập mật khẩu");
                return;
            }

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
            var request = new CreateUserRequest
            {
                Username = UsernameTextBox.Text.Trim(),
                Password = password,
                FullName = FullNameTextBox.Text.Trim(),
                Role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString()
            };

            // Disable button while processing
            var addButton = (Button)sender;
            addButton.IsEnabled = false;
            addButton.Content = "Đang xử lý...";

            try
            {
                var response = await _apiService.CreateUserAsync(request);

                if (response.Success)
                {
                    IsSuccess = true;
                    MessageBox.Show("Thêm tài khoản thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    this.Close();
                }
                else
                {
                    ShowError(response.Message ?? "Có lỗi xảy ra khi thêm tài khoản");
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

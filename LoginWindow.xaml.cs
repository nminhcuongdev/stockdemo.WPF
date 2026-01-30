using System.Windows;
using System.Windows.Controls;

namespace SataStockManagement
{
    public partial class LoginWindow : Window
    {
        private readonly ApiService _apiService;
        private bool _isPasswordVisible = false;

        public LoginWindow()
        {
            InitializeComponent();
            _apiService = new ApiService();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            UsernameTextBox.Focus();
        }

        private void Window_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (e.LeftButton == System.Windows.Input.MouseButtonState.Pressed)
            {
                DragMove();
            }
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            
        }

        private void TogglePasswordButton_Click(object sender, RoutedEventArgs e)
        {
            _isPasswordVisible = !_isPasswordVisible;

            if (_isPasswordVisible)
            {
                PasswordVisibleTextBox.Text = PasswordBox.Password;
                PasswordBox.Visibility = Visibility.Collapsed;
                PasswordVisibleTextBox.Visibility = Visibility.Visible;
                TogglePasswordButton.Content = "🙈";
            }
            else
            {
                PasswordBox.Visibility = Visibility.Visible;
                PasswordVisibleTextBox.Visibility = Visibility.Collapsed;
                TogglePasswordButton.Content = "👁️";
            }
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = _isPasswordVisible ? PasswordVisibleTextBox.Text : PasswordBox.Password;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ErrorMessage.Text = "⚠️ Vui lòng nhập tên tài khoản và mật khẩu";
                return;
            }

            LoginButton.IsEnabled = false;
            LoginButton.Content = "⏳ Đang đăng nhập...";

            var result = await _apiService.LoginAsync(username, password);

            if (result.Success)
            {
                MainWindow mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            else
            {
                ErrorMessage.Text = $"❌ {result.Message}";
            }

            LoginButton.IsEnabled = true;
            LoginButton.Content = "🚀 Đăng Nhập";
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
using System.Windows;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.WPFApp.Services;

namespace HorseTransport.WPFApp.Views;

public partial class RegisterWindow : Window
{
    private bool _isNavigatingToLogin = false;

    public RegisterWindow()
    {
        InitializeComponent();
    }

    private async void BtnRegister_Click(object sender, RoutedEventArgs e)
    {
        lblError.Visibility = Visibility.Collapsed;

        var request = new RegisterCustomerRequestDto
        {
            FullName = txtFullName.Text.Trim(),
            Email = txtEmail.Text.Trim(),
            Phone = txtPhone.Text.Trim(),
            Address = txtAddress.Text.Trim(),
            Password = txtPassword.Password,
            ConfirmPassword = txtConfirmPassword.Password
        };

        try
        {
            var authService = AppServices.GetAuthService();
            var response = await authService.RegisterCustomerAsync(request);

            if (!response.Success)
            {
                lblError.Text = response.Message ?? "Đăng ký thất bại.";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            MessageBox.Show("Đăng ký tài khoản Khách Hàng (Customer) thành công!\nVui lòng đăng nhập với tài khoản vừa tạo.", 
                "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

            // Open LoginWindow with prefilled email
            _isNavigatingToLogin = true;
            var loginWindow = new LoginWindow();
            loginWindow.txtEmail.Text = request.Email;
            loginWindow.txtPassword.Password = "";
            loginWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            lblError.Text = $"Lỗi: {ex.Message}";
            lblError.Visibility = Visibility.Visible;
        }
    }

    private void BtnBackToLogin_Click(object sender, RoutedEventArgs e)
    {
        _isNavigatingToLogin = true;
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        base.OnClosed(e);

        // Khi người dùng bấm vào dấu X để thoát cửa sổ đăng ký, tự động mở lại màn hình đăng nhập
        if (!_isNavigatingToLogin)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}

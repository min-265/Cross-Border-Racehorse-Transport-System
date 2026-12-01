using System.Windows;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.WPFApp.Services;
using HorseTransport.WPFApp.Session;

namespace HorseTransport.WPFApp.Views;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        txtEmail.Text = "customer@example.com";
        txtPassword.Password = "Password123";
    }

    private async void BtnLogin_Click(object sender, RoutedEventArgs e)
    {
        lblError.Visibility = Visibility.Collapsed;

        var request = new LoginRequestDto
        {
            Email = txtEmail.Text.Trim(),
            Password = txtPassword.Password
        };

        try
        {
            var authService = AppServices.GetAuthService();
            var response = await authService.LoginAsync(request);

            if (!response.Success || response.User == null)
            {
                lblError.Text = response.Message ?? "Đăng nhập thất bại.";
                lblError.Visibility = Visibility.Visible;
                return;
            }

            // Set session
            UserSession.CurrentUser = response.User;

            // Open MainWindow
            var mainWindow = new MainWindow();
            mainWindow.Show();
            Close();
        }
        catch (Exception ex)
        {
            lblError.Text = $"Lỗi kết nối CSDL: {ex.Message}";
            lblError.Visibility = Visibility.Visible;
        }
    }

    private void BtnGoToRegister_Click(object sender, RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow();
        registerWindow.Show();
        Close();
    }

    private void BtnQuickManager_Click(object sender, RoutedEventArgs e)
    {
        txtEmail.Text = "manager@example.com";
        txtPassword.Password = "Password123";
        BtnLogin_Click(sender, e);
    }

    private void BtnQuickSpecialist_Click(object sender, RoutedEventArgs e)
    {
        txtEmail.Text = "specialist@example.com";
        txtPassword.Password = "Password123";
        BtnLogin_Click(sender, e);
    }
}

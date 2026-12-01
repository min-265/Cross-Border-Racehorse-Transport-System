using System.Windows;
using System.Windows.Threading;

namespace HorseTransport.WPFApp;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += App_DispatcherUnhandledException;
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show($"Đã xảy ra lỗi:\n{e.Exception.Message}\n\nChi tiết:\n{e.Exception.InnerException?.Message}", 
            "Lỗi Ứng Dụng", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }
}

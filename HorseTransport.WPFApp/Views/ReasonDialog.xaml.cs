using System.Windows;

namespace HorseTransport.WPFApp.Views;

public partial class ReasonDialog : Window
{
    public string ReasonText { get; private set; } = string.Empty;

    public ReasonDialog(string title, string prompt)
    {
        InitializeComponent();
        Title = title;
        lblPrompt.Text = prompt;
    }

    private void BtnConfirm_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtReason.Text))
        {
            MessageBox.Show("Vui lòng nhập nội dung trước khi xác nhận.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        ReasonText = txtReason.Text.Trim();
        DialogResult = true;
        Close();
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

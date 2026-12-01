using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.WPFApp.Services;

namespace HorseTransport.WPFApp.Views;

public partial class UploadDocDialog : Window
{
    private readonly int _horseId;
    private readonly int? _shipmentId;
    private readonly int _uploaderId;

    public UploadDocDialog(int horseId, string horseName, int? shipmentId, int uploaderId)
    {
        InitializeComponent();
        _horseId = horseId;
        _shipmentId = shipmentId;
        _uploaderId = uploaderId;
        lblHorseInfo.Text = $"Nộp hồ sơ cho ngựa: {horseName} (Mã #{horseId})";
    }

    private void BtnBrowse_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Title = "Chọn tệp chứng từ kiểm dịch",
            Filter = "Tài liệu (*.pdf;*.jpg;*.png;*.docx)|*.pdf;*.jpg;*.png;*.docx|Tất cả tệp (*.*)|*.*"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            txtFilePath.Text = openFileDialog.FileName;
        }
    }

    private async void BtnUpload_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDocNumber.Text))
        {
            MessageBox.Show("Vui lòng nhập số hiệu chứng chỉ / mã giấy phép (*).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtDocNumber.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtFilePath.Text))
        {
            MessageBox.Show("Vui lòng chọn tệp đính kèm chứng từ trước khi nộp (*).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!dpIssueDate.SelectedDate.HasValue)
        {
            MessageBox.Show("Vui lòng chọn ngày cấp giấy tờ (*).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            dpIssueDate.Focus();
            return;
        }

        if (!dpExpiryDate.SelectedDate.HasValue)
        {
            MessageBox.Show("Vui lòng chọn ngày hết hạn của giấy tờ (*).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            dpExpiryDate.Focus();
            return;
        }

        if (dpExpiryDate.SelectedDate.Value <= dpIssueDate.SelectedDate.Value)
        {
            MessageBox.Show("Ngày hết hạn phải lớn hơn ngày cấp chứng từ.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            dpExpiryDate.Focus();
            return;
        }

        string docType = "horse_passport";
        if (cboDocType.SelectedItem is ComboBoxItem item)
        {
            if (item.Tag != null)
            {
                docType = item.Tag.ToString()!;
            }
            else
            {
                string text = item.Content.ToString()!.ToLower();
                if (text.Contains("hộ chiếu") || text.Contains("passport")) docType = "horse_passport";
                else if (text.Contains("tiêm phòng") || text.Contains("vaccination")) docType = "vaccination_certificate";
                else if (text.Contains("kiểm dịch") || text.Contains("health")) docType = "health_certificate";
                else if (text.Contains("nhập khẩu") || text.Contains("import")) docType = "import_permit";
                else if (text.Contains("xuất khẩu") || text.Contains("export")) docType = "export_permit";
            }
        }

        var dto = new UploadDocumentDto
        {
            ShipmentId = _shipmentId,
            HorseId = _horseId,
            DocType = docType,
            DocNumber = txtDocNumber.Text.Trim(),
            FileUrl = txtFilePath.Text.Trim(),
            IssueDate = dpIssueDate.SelectedDate,
            ExpiryDate = dpExpiryDate.SelectedDate
        };

        try
        {
            var docService = AppServices.GetDocumentService();
            await docService.UploadDocumentAsync(dto, _uploaderId);
            MessageBox.Show("Nộp chứng từ kiểm dịch thành công! Hồ sơ đang ở trạng thái 'Chờ thẩm định'.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

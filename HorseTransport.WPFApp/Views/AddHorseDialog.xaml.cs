using System.Windows;
using System.Windows.Controls;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.WPFApp.Services;

namespace HorseTransport.WPFApp.Views;

public partial class AddHorseDialog : Window
{
    private readonly int _ownerId;
    private readonly HorseDto? _horseToEdit;

    public AddHorseDialog(int ownerId, HorseDto? horseToEdit = null)
    {
        InitializeComponent();
        _ownerId = ownerId;
        _horseToEdit = horseToEdit;

        if (_horseToEdit != null)
        {
            Title = "Chỉnh Sửa Hồ Sơ Ngựa";
            lblHeaderTitle.Text = "Chỉnh sửa hồ sơ ngựa";
            btnSave.Content = "Cập nhật";

            txtName.Text = _horseToEdit.Name;
            txtBreed.Text = _horseToEdit.Breed;
            txtMicrochip.Text = _horseToEdit.MicrochipNo;
            txtPassport.Text = _horseToEdit.PassportNo;
            txtColor.Text = _horseToEdit.Color;
            txtWeight.Text = _horseToEdit.Weight;
            txtMedical.Text = _horseToEdit.MedicalStatus;
            txtSpecialRequirements.Text = _horseToEdit.SpecialRequirements;

            string g = (_horseToEdit.Gender ?? "").ToLower();
            if (g.Contains("female")) cboGender.SelectedIndex = 1;
            else if (g.Contains("male")) cboGender.SelectedIndex = 0;
            else cboGender.SelectedIndex = 2; // Gelding
        }
    }

    private async void BtnSave_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text))
        {
            MessageBox.Show("Vui lòng nhập tên ngựa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtName.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBreed.Text))
        {
            MessageBox.Show("Vui lòng nhập giống ngựa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtBreed.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtMicrochip.Text))
        {
            MessageBox.Show("Vui lòng nhập mã số vi mạch (Microchip).", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtMicrochip.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtColor.Text))
        {
            MessageBox.Show("Vui lòng nhập màu lông.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtColor.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtWeight.Text))
        {
            MessageBox.Show("Vui lòng nhập cân nặng.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtWeight.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtMedical.Text))
        {
            MessageBox.Show("Vui lòng nhập tình trạng y tế / sức khỏe.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            txtMedical.Focus();
            return;
        }

        string gender = "gelding";
        if (cboGender.SelectedItem is ComboBoxItem item)
        {
            string text = item.Content.ToString()!.ToLower();
            if (text.Contains("female")) gender = "female";
            else if (text.Contains("male")) gender = "male";
            else gender = "gelding";
        }

        var dto = new CreateHorseDto
        {
            Name = txtName.Text.Trim(),
            Breed = txtBreed.Text.Trim(),
            Gender = gender,
            MicrochipNo = txtMicrochip.Text.Trim(),
            PassportNo = string.IsNullOrWhiteSpace(txtPassport.Text) ? null : txtPassport.Text.Trim(),
            Color = txtColor.Text.Trim(),
            Weight = txtWeight.Text.Trim(),
            MedicalStatus = txtMedical.Text.Trim(),
            SpecialRequirements = string.IsNullOrWhiteSpace(txtSpecialRequirements.Text) ? null : txtSpecialRequirements.Text.Trim()
        };

        try
        {
            var horseService = AppServices.GetHorseService();
            if (_horseToEdit != null)
            {
                await horseService.UpdateHorseAsync(_horseToEdit.HorseId, dto, _ownerId);
                MessageBox.Show("Cập nhật hồ sơ ngựa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                await horseService.CreateHorseAsync(dto, _ownerId);
                MessageBox.Show("Thêm hồ sơ ngựa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            if (msg.Contains("IX_Horse_MicrochipNo") || msg.Contains("duplicate key"))
            {
                msg = "Mã số vi mạch (Microchip) này đã tồn tại trong hệ thống. Vui lòng kiểm tra lại.";
            }
            MessageBox.Show($"Lỗi khi lưu: {msg}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void BtnCancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}

using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HorseTransport.BusinessLogic.DTOs;
using HorseTransport.BusinessLogic.Enums;
using HorseTransport.WPFApp.Services;
using HorseTransport.WPFApp.Session;
using HorseTransport.WPFApp.Views;

namespace HorseTransport.WPFApp;

public class SelectableHorseItem
{
    public HorseDto Horse { get; set; } = null!;
    public bool IsSelected { get; set; }
    public decimal DeclaredValue { get; set; } = 500000000m;
    public string DeclaredCurrency { get; set; } = "VND";
    public string InsurancePackage { get; set; } = "basic";
    public string? Notes { get; set; }
}

public class ShipmentComboItem
{
    public int ShipmentId { get; set; }
    public string DisplayInfo { get; set; } = string.Empty;
}

public partial class MainWindow : Window
{
    private readonly ObservableCollection<SelectableHorseItem> _selectableHorses = new();
    private ShipmentDetailDto? _selectedCustomerShipment;
    private ShipmentDto? _selectedManagerShipment;
    private TransportDocumentDto? _selectedSpecialistDoc;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        if (!UserSession.IsLoggedIn)
        {
            var login = new LoginWindow();
            login.Show();
            Close();
            return;
        }

        // Configure user info (remove duplicate role suffix from FullName if present)
        string displayName = UserSession.CurrentUser!.FullName;
        int parenIndex = displayName.IndexOf('(');
        if (parenIndex > 0)
        {
            displayName = displayName.Substring(0, parenIndex).Trim();
        }
        lblUserName.Text = displayName;
        lblUserRole.Text = $"[{UserSession.CurrentUser.RoleName}]";

        // Setup Role tabs
        ConfigureTabsByRole();

        // Load initial data
        await LoadInitialDataAsync();
    }

    private void ConfigureTabsByRole()
    {
        bool isCust = UserSession.IsCustomer;
        bool isMgr = UserSession.IsManager;
        bool isSpec = UserSession.IsSpecialist;

        tabCustomerHorses.Visibility = isCust ? Visibility.Visible : Visibility.Collapsed;
        tabCustomerCreateShipment.Visibility = isCust ? Visibility.Visible : Visibility.Collapsed;
        tabCustomerShipments.Visibility = isCust ? Visibility.Visible : Visibility.Collapsed;

        tabManagerReview.Visibility = isMgr ? Visibility.Visible : Visibility.Collapsed;

        tabSpecialistDocs.Visibility = isSpec ? Visibility.Visible : Visibility.Collapsed;
        tabSpecialistCompliance.Visibility = isSpec ? Visibility.Visible : Visibility.Collapsed;

        if (isCust) mainTabControl.SelectedItem = tabCustomerHorses;
        else if (isMgr) mainTabControl.SelectedItem = tabManagerReview;
        else if (isSpec) mainTabControl.SelectedItem = tabSpecialistDocs;
    }

    private async Task LoadInitialDataAsync()
    {
        try
        {
            if (UserSession.IsCustomer)
            {
                txtContactName.Text = UserSession.CurrentUser!.FullName;
                txtContactPhone.Text = UserSession.CurrentUser!.Phone ?? "0912345678";
                txtContactEmail.Text = UserSession.CurrentUser!.Email;
                txtContactAddress.Text = UserSession.CurrentUser!.Address ?? "TP.HCM";
                dpDepartureDate.SelectedDate = DateTime.Today.AddDays(7);

                await LoadCustomerHorsesAsync();
                await LoadCustomerShipmentsAsync();
            }
            else if (UserSession.IsManager)
            {
                await LoadManagerShipmentsAsync();
            }
            else if (UserSession.IsSpecialist)
            {
                await LoadSpecialistDocsAsync();
                await LoadApprovedShipmentsForComplianceAsync();
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tải dữ liệu ban đầu: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ========================================================================
    // CUSTOMER LOGIC
    // ========================================================================
    private async Task LoadCustomerHorsesAsync()
    {
        var horseService = AppServices.GetHorseService();
        var horses = await horseService.GetHorsesByOwnerAsync(UserSession.CurrentUser!.UserId);

        dgHorses.ItemsSource = horses;

        _selectableHorses.Clear();
        foreach (var h in horses)
        {
            _selectableHorses.Add(new SelectableHorseItem
            {
                Horse = h,
                IsSelected = false,
                DeclaredValue = 500000000m,
                DeclaredCurrency = "VND",
                InsurancePackage = "basic"
            });
        }
        dgSelectableHorses.ItemsSource = _selectableHorses;
    }

    private async void BtnRefreshHorses_Click(object sender, RoutedEventArgs e)
    {
        await LoadCustomerHorsesAsync();
    }

    private async void BtnAddHorse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddHorseDialog(UserSession.CurrentUser!.UserId);
        if (dialog.ShowDialog() == true)
        {
            await LoadCustomerHorsesAsync();
        }
    }

    private async void BtnEditHorse_Click(object sender, RoutedEventArgs e)
    {
        if (dgHorses.SelectedItem is not HorseDto selected)
        {
            MessageBox.Show("Vui lòng chọn 1 con ngựa trong danh sách để chỉnh sửa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var dialog = new AddHorseDialog(UserSession.CurrentUser!.UserId, selected);
        if (dialog.ShowDialog() == true)
        {
            await LoadCustomerHorsesAsync();
        }
    }

    private async void BtnDeleteHorse_Click(object sender, RoutedEventArgs e)
    {
        if (dgHorses.SelectedItem is not HorseDto selected)
        {
            MessageBox.Show("Vui lòng chọn 1 con ngựa trong danh sách để xóa.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Bạn có chắc chắn muốn xóa hồ sơ ngựa '{selected.Name}' (Mã: #{selected.HorseId}) không?", 
            "Xác nhận xóa", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                var horseService = AppServices.GetHorseService();
                bool ok = await horseService.DeleteHorseAsync(selected.HorseId, UserSession.CurrentUser!.UserId);
                if (ok)
                {
                    MessageBox.Show("Đã xóa hồ sơ ngựa thành công!", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
                    await LoadCustomerHorsesAsync();
                }
                else
                {
                    MessageBox.Show("Không thể xóa hồ sơ ngựa này.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa hồ sơ ngựa: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void BtnRecalculate_Click(object sender, RoutedEventArgs e)
    {
        var selected = _selectableHorses.Where(x => x.IsSelected).ToList();
        var calc = AppServices.GetInsuranceCalculator();
        decimal totalInsuranceFee = 0;

        foreach (var item in selected)
        {
            var (_, fee, _, _) = calc.CalculateInsurance(item.DeclaredValue, item.DeclaredCurrency, item.InsurancePackage);
            totalInsuranceFee += fee;
        }

        lblCalcSummary.Text = $"Số ngựa chọn: {selected.Count} con | Cước vận chuyển: Chờ Manager báo giá | Phí bảo hiểm tạm tính: {totalInsuranceFee:#,##0} VNĐ";
    }

    private async void BtnSubmitShipment_Click(object sender, RoutedEventArgs e)
    {
        var selected = _selectableHorses.Where(x => x.IsSelected).ToList();
        if (selected.Count == 0)
        {
            MessageBox.Show("Vui lòng chọn ít nhất 1 con ngựa để vận chuyển.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtOrigin.Text) || string.IsNullOrWhiteSpace(txtDestination.Text))
        {
            MessageBox.Show("Vui lòng nhập nơi xuất phát và nơi đến.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        string transportMode = "air";
        if (cboTransportMode.SelectedItem is ComboBoxItem itemMode && itemMode.Content.ToString()!.ToLower().Contains("road"))
            transportMode = "road";

        string bookingType = "dedicated_charter"; // Cố định là Bao chuyến

        var requestDto = new CreateShipmentRequestDto
        {
            ContactName = txtContactName.Text.Trim(),
            ContactPhone = txtContactPhone.Text.Trim(),
            ContactEmail = txtContactEmail.Text.Trim(),
            ContactAddress = txtContactAddress.Text.Trim(),
            OriginLocation = txtOrigin.Text.Trim(),
            DestinationLocation = txtDestination.Text.Trim(),
            TransportMode = transportMode,
            BookingType = bookingType,
            DepartureDate = dpDepartureDate.SelectedDate,
            SpecialRequirements = txtSpecialReq.Text.Trim(),
            SelectedHorses = selected.Select(s => new ShipmentHorseSelectionDto
            {
                HorseId = s.Horse.HorseId,
                DeclaredValue = s.DeclaredValue,
                DeclaredCurrency = s.DeclaredCurrency,
                InsurancePackage = s.InsurancePackage,
                Notes = s.Notes
            }).ToList()
        };

        try
        {
            var shipmentService = AppServices.GetShipmentService();
            var created = await shipmentService.CreateShipmentAsync(requestDto, UserSession.CurrentUser!.UserId);

            MessageBox.Show($"Tạo yêu cầu vận chuyển thành công! Mã đơn: #{created.ShipmentId}. Trạng thái: 'Chờ phê duyệt' (đang chờ Logistics Manager thẩm định và báo giá).", 
                "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

            await LoadCustomerShipmentsAsync();
            mainTabControl.SelectedItem = tabCustomerShipments;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi tạo đơn: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task LoadCustomerShipmentsAsync()
    {
        var shipmentService = AppServices.GetShipmentService();
        var shipments = (await shipmentService.GetShipmentsAsync(customerId: UserSession.CurrentUser!.UserId)).ToList();
        dgCustomerShipments.ItemsSource = shipments;

        if (shipments.Count > 0)
        {
            dgCustomerShipments.SelectedIndex = 0;
        }
        else
        {
            _selectedCustomerShipment = null;
            dgShipmentHorsesDetail.ItemsSource = null;
            dgCustomerDocs.ItemsSource = null;
        }
    }

    private async void BtnRefreshMyShipments_Click(object sender, RoutedEventArgs e)
    {
        await LoadCustomerShipmentsAsync();
    }

    private async void DgCustomerShipments_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgCustomerShipments.SelectedItem is ShipmentDto selected)
        {
            var shipmentService = AppServices.GetShipmentService();
            _selectedCustomerShipment = await shipmentService.GetShipmentDetailAsync(selected.ShipmentId);

            if (_selectedCustomerShipment != null)
            {
                dgShipmentHorsesDetail.ItemsSource = _selectedCustomerShipment.Horses;
                dgCustomerDocs.ItemsSource = _selectedCustomerShipment.Documents;

                btnCancelOrder.IsEnabled = _selectedCustomerShipment.Status == ShipmentStatuses.Requested ||
                                           _selectedCustomerShipment.Status == ShipmentStatuses.ChangeRequested;

                if (_selectedCustomerShipment.Status == ShipmentStatuses.ChangeRequested)
                {
                    pnlCustomerNotes.Visibility = Visibility.Visible;
                    lblCustomerNotes.Text = $"⚠️ Manager yêu cầu chỉnh sửa: {_selectedCustomerShipment.ChangeRequestNotes}";
                }
                else if (_selectedCustomerShipment.Status == ShipmentStatuses.Rejected)
                {
                    pnlCustomerNotes.Visibility = Visibility.Visible;
                    lblCustomerNotes.Text = $"❌ Manager đã từ chối: {_selectedCustomerShipment.RejectionReason}";
                }
                else
                {
                    pnlCustomerNotes.Visibility = Visibility.Collapsed;
                }
            }
        }
    }

    private async void BtnCancelOrder_Click(object sender, RoutedEventArgs e)
    {
        var targetShipment = _selectedCustomerShipment;
        if (targetShipment == null && dgCustomerShipments.SelectedItem is ShipmentDto sel)
        {
            var shipmentService = AppServices.GetShipmentService();
            targetShipment = await shipmentService.GetShipmentDetailAsync(sel.ShipmentId);
        }

        if (targetShipment == null)
        {
            MessageBox.Show("Vui lòng bấm chọn một đơn hàng trong danh sách trước khi hủy.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (targetShipment.Status == ShipmentStatuses.Cancelled)
        {
            MessageBox.Show($"Đơn hàng #{targetShipment.ShipmentId} đã ở trạng thái 'Đã hủy'.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show($"Bạn có chắc chắn muốn hủy đơn hàng #{targetShipment.ShipmentId}?", 
            "Xác nhận hủy đơn", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            try
            {
                var shipmentService = AppServices.GetShipmentService();
                await shipmentService.CancelShipmentAsync(targetShipment.ShipmentId, UserSession.CurrentUser!.UserId);
                MessageBox.Show("Đã hủy đơn hàng thành công!", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadCustomerShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hủy đơn: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void BtnUploadDoc_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedCustomerShipment == null)
        {
            MessageBox.Show("Vui lòng chọn một đơn hàng trước.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (dgShipmentHorsesDetail.SelectedItem is not ShipmentHorseDto selectedHorse)
        {
            if (_selectedCustomerShipment.Horses.Count > 0)
                selectedHorse = _selectedCustomerShipment.Horses[0];
            else
            {
                MessageBox.Show("Đơn hàng không có ngựa.", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
        }

        var dialog = new UploadDocDialog(selectedHorse.HorseId, selectedHorse.HorseName, _selectedCustomerShipment.ShipmentId, UserSession.CurrentUser!.UserId);
        if (dialog.ShowDialog() == true)
        {
            var shipmentService = AppServices.GetShipmentService();
            _selectedCustomerShipment = await shipmentService.GetShipmentDetailAsync(_selectedCustomerShipment.ShipmentId);
            if (_selectedCustomerShipment != null)
                dgCustomerDocs.ItemsSource = _selectedCustomerShipment.Documents;
        }
    }

    // ========================================================================
    // LOGISTICS MANAGER LOGIC (FLOW 1)
    // ========================================================================
    private async Task LoadManagerShipmentsAsync()
    {
        var shipmentService = AppServices.GetShipmentService();
        string? filterStatus = null;

        if (cboManagerFilter.SelectedItem is ComboBoxItem item)
        {
            string tag = item.Tag?.ToString() ?? item.Content.ToString()!;
            if (tag == "pending" || tag.Contains("chờ duyệt"))
                filterStatus = null; // Sẽ lọc client-side cho cả requested và change_requested
            else if (tag != "all" && !tag.Contains("Tất cả"))
                filterStatus = tag;
        }

        var shipments = await shipmentService.GetShipmentsAsync(status: filterStatus);

        if (cboManagerFilter.SelectedIndex == 0)
        {
            shipments = shipments.Where(s => s.Status == ShipmentStatuses.Requested || s.Status == ShipmentStatuses.ChangeRequested).ToList();
        }

        dgManagerShipments.ItemsSource = shipments;
    }

    private async void CboManagerFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) await LoadManagerShipmentsAsync();
    }

    private async void BtnRefreshManagerShipments_Click(object sender, RoutedEventArgs e)
    {
        await LoadManagerShipmentsAsync();
    }

    private async void DgManagerShipments_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgManagerShipments.SelectedItem is ShipmentDto selected)
        {
            _selectedManagerShipment = selected;
            var shipmentService = AppServices.GetShipmentService();
            var detail = await shipmentService.GetShipmentDetailAsync(selected.ShipmentId);

            if (detail != null)
            {
                lblMgrShipmentId.Text = $"Mã đơn: #{detail.ShipmentId} - Khách: {detail.CustomerName} ({detail.ContactPhone})";
                lblMgrRoute.Text = $"Tuyến: {detail.OriginLocation} ➔ {detail.DestinationLocation} ({detail.TransportMode})";
                lblMgrBooking.Text = $"Hình thức: Bao chuyến (Dedicated Charter) | Số lượng ngựa: {detail.RequestedHorseCount} con";
                lblMgrInsurance.Text = $"Tổng phí bảo hiểm đã ghi nhận: {detail.InsuranceFee:#,##0} VNĐ";

                dgMgrHorses.ItemsSource = detail.Horses;

                txtDedicatedFreight.Text = detail.TransportCost?.ToString("0") ?? "80000000";
                RecalculateManagerTotal();
            }
        }
    }

    private void TxtQuote_TextChanged(object sender, TextChangedEventArgs e)
    {
        RecalculateManagerTotal();
    }

    private void RecalculateManagerTotal()
    {
        if (_selectedManagerShipment == null) return;

        decimal freight = 0;
        decimal.TryParse(txtDedicatedFreight.Text, out freight);

        decimal totalCost = freight + _selectedManagerShipment.InsuranceFee;
        lblCalcFreight.Text = $"Cước vận chuyển bao chuyến: {freight:#,##0} VNĐ";
        lblCalcTotalCost.Text = $"TỔNG CHI PHÍ BÁO GIÁ: {totalCost:#,##0} VNĐ";
    }

    private async void BtnApprove_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedManagerShipment == null)
        {
            MessageBox.Show("Vui lòng chọn đơn hàng cần phê duyệt.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(txtDedicatedFreight.Text, out decimal freight) || freight <= 0)
        {
            MessageBox.Show("Vui lòng nhập cước phí vận chuyển bao chuyến hợp lệ > 0.", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var approvalDto = new ShipmentApprovalDto
        {
            ShipmentId = _selectedManagerShipment.ShipmentId,
            TransportCost = freight
        };

        try
        {
            var shipmentService = AppServices.GetShipmentService();
            await shipmentService.ApproveShipmentAsync(approvalDto, UserSession.CurrentUser!.UserId);

            MessageBox.Show($"Phê duyệt báo giá thành công cho đơn #{_selectedManagerShipment.ShipmentId}! Trạng thái chuyển thành 'Đã phê duyệt'.",
                "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);

            await LoadManagerShipmentsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi phê duyệt: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnRequestChange_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedManagerShipment == null) return;

        var dialog = new ReasonDialog("Yêu Cầu Khách Hàng Chỉnh Sửa", "Nhập nội dung/hạng mục yêu cầu khách hàng chỉnh sửa:");
        if (dialog.ShowDialog() == true)
        {
            try
            {
                var shipmentService = AppServices.GetShipmentService();
                await shipmentService.RequestChangesAsync(new ShipmentChangeRequestDto
                {
                    ShipmentId = _selectedManagerShipment.ShipmentId,
                    ChangeRequestNotes = dialog.ReasonText
                }, UserSession.CurrentUser!.UserId);

                MessageBox.Show("Đã gửi yêu cầu chỉnh sửa đến khách hàng. Đơn chuyển sang trạng thái 'Yêu cầu sửa đổi'.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadManagerShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void BtnReject_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedManagerShipment == null) return;

        var dialog = new ReasonDialog("Từ Chối Đơn Vận Chuyển", "Nhập lý do từ chối đơn hàng này:");
        if (dialog.ShowDialog() == true)
        {
            try
            {
                var shipmentService = AppServices.GetShipmentService();
                await shipmentService.RejectShipmentAsync(new ShipmentRejectionDto
                {
                    ShipmentId = _selectedManagerShipment.ShipmentId,
                    RejectionReason = dialog.ReasonText
                }, UserSession.CurrentUser!.UserId);

                MessageBox.Show("Đã từ chối đơn vận chuyển. Trạng thái chuyển sang 'Đã từ chối'.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                await LoadManagerShipmentsAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // ========================================================================
    // TRANSPORT SPECIALIST LOGIC (FLOW 2)
    // ========================================================================
    private async Task LoadSpecialistDocsAsync()
    {
        var docService = AppServices.GetDocumentService();
        string? filterStatus = null;

        if (cboDocStatusFilter.SelectedItem is ComboBoxItem item)
        {
            string tag = item.Tag?.ToString() ?? item.Content.ToString()!;
            if (tag != "all" && !tag.Contains("Tất cả"))
                filterStatus = tag;
        }

        var docs = await docService.GetDocumentsAsync(status: filterStatus);
        dgSpecialistDocs.ItemsSource = docs;
    }

    private async void CboDocStatusFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (IsLoaded) await LoadSpecialistDocsAsync();
    }

    private async void BtnRefreshSpecialistDocs_Click(object sender, RoutedEventArgs e)
    {
        await LoadSpecialistDocsAsync();
    }

    private void DgSpecialistDocs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgSpecialistDocs.SelectedItem is TransportDocumentDto selected)
        {
            _selectedSpecialistDoc = selected;
            lblSpecDocId.Text = $"Mã hồ sơ: #{selected.DocumentId} (Đơn #{selected.ShipmentId})";
            lblSpecHorse.Text = $"Ngựa: {selected.HorseName} | Người nộp: {selected.UploaderName}";
            lblSpecDocType.Text = $"Loại: {TranslateDocType(selected.DocType)} (Số hiệu: {selected.DocNumber ?? "N/A"})";
            lblSpecFileUrl.Text = $"Tệp đính kèm: {selected.FileUrl}";
            dpSpecExpiryDate.SelectedDate = selected.ExpiryDate ?? DateTime.Today.AddYears(1);
            txtSpecNotes.Text = selected.ReviewerNotes ?? "";
        }
    }

    private static string TranslateDocType(string docType) => docType switch
    {
        "horse_passport" => "Hộ chiếu ngựa quốc tế",
        "vaccination_certificate" => "Chứng nhận tiêm phòng cúm",
        "health_certificate" => "Giấy kiểm dịch thú y",
        "import_permit" => "Giấy phép nhập khẩu",
        "export_permit" => "Giấy phép xuất khẩu",
        _ => docType
    };

    private void BtnOpenFile_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedSpecialistDoc == null || string.IsNullOrWhiteSpace(_selectedSpecialistDoc.FileUrl))
        {
            MessageBox.Show("Không có đường dẫn tệp để mở.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            if (File.Exists(_selectedSpecialistDoc.FileUrl))
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = _selectedSpecialistDoc.FileUrl,
                    UseShellExecute = true
                });
            }
            else
            {
                MessageBox.Show($"Tệp đính kèm tại đường dẫn:\n{_selectedSpecialistDoc.FileUrl}\n(Tệp mẫu mô phỏng)", "Thông tin tệp", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể mở tệp: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnApproveDoc_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedSpecialistDoc == null)
        {
            MessageBox.Show("Vui lòng chọn hồ sơ cần thẩm định.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var docService = AppServices.GetDocumentService();
            await docService.ReviewDocumentAsync(new ReviewDocumentDto
            {
                DocumentId = _selectedSpecialistDoc.DocumentId,
                Status = DocumentStatuses.Approved,
                ReviewerNotes = txtSpecNotes.Text.Trim(),
                ExpiryDate = dpSpecExpiryDate.SelectedDate
            }, UserSession.CurrentUser!.UserId);

            MessageBox.Show($"Đã chấp thuận chứng từ #{_selectedSpecialistDoc.DocumentId} thành công! Trạng thái chuyển thành 'Đã chấp thuận'.", "Thành công", MessageBoxButton.OK, MessageBoxImage.Information);
            await LoadSpecialistDocsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void BtnRejectDoc_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedSpecialistDoc == null) return;

        if (string.IsNullOrWhiteSpace(txtSpecNotes.Text))
        {
            MessageBox.Show("Vui lòng nhập lý do từ chối vào ô 'Ghi chú thẩm định'.", "Cảnh báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var docService = AppServices.GetDocumentService();
            await docService.ReviewDocumentAsync(new ReviewDocumentDto
            {
                DocumentId = _selectedSpecialistDoc.DocumentId,
                Status = DocumentStatuses.Rejected,
                ReviewerNotes = txtSpecNotes.Text.Trim(),
                ExpiryDate = dpSpecExpiryDate.SelectedDate
            }, UserSession.CurrentUser!.UserId);

            MessageBox.Show($"Đã từ chối chứng từ #{_selectedSpecialistDoc.DocumentId}. Trạng thái chuyển thành 'Bị từ chối'.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
            await LoadSpecialistDocsAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async Task LoadApprovedShipmentsForComplianceAsync()
    {
        var shipmentService = AppServices.GetShipmentService();
        var approvedShipments = await shipmentService.GetShipmentsAsync(status: ShipmentStatuses.Approved);

        var comboList = approvedShipments.Select(s => new ShipmentComboItem
        {
            ShipmentId = s.ShipmentId,
            DisplayInfo = $"Đơn #{s.ShipmentId} - {s.CustomerName} ({s.OriginLocation} ➔ {s.DestinationLocation})"
        }).ToList();

        cboApprovedShipments.ItemsSource = comboList;
        if (comboList.Count > 0) cboApprovedShipments.SelectedIndex = 0;
    }

    private async void BtnCheckCompliance_Click(object sender, RoutedEventArgs e)
    {
        if (cboApprovedShipments.SelectedItem is not ShipmentComboItem selected)
        {
            MessageBox.Show("Vui lòng chọn một đơn vận chuyển đã duyệt để kiểm tra.", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            var docService = AppServices.GetDocumentService();
            var checkResult = await docService.CheckShipmentComplianceAsync(selected.ShipmentId);

            pnlComplianceBanner.Visibility = Visibility.Visible;
            if (checkResult.IsReadyToDepart)
            {
                pnlComplianceBanner.Background = new SolidColorBrush(Color.FromRgb(220, 252, 231)); // Xanh lá nhạt
                lblComplianceTitle.Text = "✅ ĐỦ ĐIỀU KIỆN KHỞI HÀNH (READY TO DEPART)";
                lblComplianceTitle.Foreground = new SolidColorBrush(Color.FromRgb(22, 101, 52));
                lblComplianceDetails.Text = $"Tất cả {checkResult.TotalApproved}/{checkResult.TotalRequired} chứng từ bắt buộc đều đã được thẩm định và còn hạn hợp lệ.";
            }
            else
            {
                pnlComplianceBanner.Background = new SolidColorBrush(Color.FromRgb(254, 226, 226)); // Đỏ nhạt
                lblComplianceTitle.Text = "❌ CHƯA ĐỦ ĐIỀU KIỆN KHỞI HÀNH (NOT READY TO DEPART)";
                lblComplianceTitle.Foreground = new SolidColorBrush(Color.FromRgb(153, 27, 27));
                lblComplianceDetails.Text = $"Chỉ có {checkResult.TotalApproved}/{checkResult.TotalRequired} chứng từ hợp lệ. Vui lòng kiểm tra các mục còn thiếu hoặc hết hạn bên dưới.";
            }

            dgComplianceItems.ItemsSource = checkResult.Items;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi kiểm tra tính tuân thủ: {ex.Message}", "Lỗi", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // ========================================================================
    // LOGOUT
    // ========================================================================
    private void BtnLogout_Click(object sender, RoutedEventArgs e)
    {
        UserSession.Logout();
        var login = new LoginWindow();
        login.Show();
        Close();
    }
}

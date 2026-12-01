using System.Globalization;
using System.Windows.Data;

namespace HorseTransport.WPFApp.Converters;

public class DisplayTextConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        if (value == null) return string.Empty;
        string key = value.ToString()!.Trim();

        return key.ToLower() switch
        {
            // Trạng thái đơn hàng (Shipment Status)
            "requested" => "Chờ phê duyệt",
            "change_requested" => "Yêu cầu sửa đổi",
            "approved" => "Đã phê duyệt",
            "rejected" => "Bị từ chối",
            "in_transit" => "Đang vận chuyển",
            "completed" => "Hoàn thành",
            "cancelled" => "Đã hủy",

            // Trạng thái chứng từ (Document Status)
            "submitted" => "Chờ thẩm định",
            "expired" => "Đã hết hạn",

            // Trạng thái hồ sơ ngựa (Horse Status)
            "active" => "Đang hoạt động",
            "retired" => "Đã nghỉ hưu",
            "deceased" => "Đã mất",

            // Loại chứng từ kiểm dịch (Document Type)
            "horse_passport" => "Hộ chiếu ngựa quốc tế",
            "vaccination_certificate" => "Chứng nhận tiêm phòng cúm",
            "health_certificate" => "Giấy kiểm dịch thú y",
            "import_permit" => "Giấy phép nhập khẩu",
            "export_permit" => "Giấy phép xuất khẩu",

            // Phương thức vận chuyển & Gói đặt chỗ
            "dedicated_charter" => "Bao chuyến",
            "shared_stall" => "Ghép chuồng",
            "air" => "Hàng không",
            "road" => "Đường bộ",

            // Giới tính ngựa
            "male" => "Đực",
            "female" => "Cái",
            "gelding" => "Thiến",

            // Gói bảo hiểm
            "basic" => "Cơ bản (Basic)",
            "standard" => "Tiêu chuẩn (Standard)",
            "premium" => "Cao cấp (Premium)",

            _ => key
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotImplementedException();
    }
}

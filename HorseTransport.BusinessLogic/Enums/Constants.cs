namespace HorseTransport.BusinessLogic.Enums;

public static class RoleNames
{
    public const string Customer = "Customer";
    public const string LogisticsManager = "Logistics Manager";
    public const string TransportSpecialist = "Transport Specialist";
}

public static class ShipmentStatuses
{
    public const string Requested = "requested";
    public const string ChangeRequested = "change_requested";
    public const string Approved = "approved";
    public const string Rejected = "rejected";
    public const string Cancelled = "cancelled";
}

public static class BookingTypes
{
    public const string SharedStall = "shared_stall";
    public const string DedicatedCharter = "dedicated_charter";
}

public static class TransportModes
{
    public const string Road = "road";
    public const string Air = "air";
}

public static class InsurancePackages
{
    public const string Basic = "basic";
    public const string Standard = "standard";
    public const string Premium = "premium";
}

public static class DocumentStatuses
{
    public const string Draft = "draft";
    public const string Submitted = "submitted";
    public const string Approved = "approved";
    public const string Rejected = "rejected";
    public const string Expired = "expired";
}

public static class AuthorityApprovalStatuses
{
    public const string Pending = "pending";
    public const string Approved = "approved";
    public const string Rejected = "rejected";
}

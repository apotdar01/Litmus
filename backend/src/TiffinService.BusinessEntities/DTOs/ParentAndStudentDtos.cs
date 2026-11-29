namespace TiffinService.BusinessEntities.DTOs;

public record RegisterStudentRequest(
    string FullName,
    Guid SchoolId,
    Guid AreaId,
    string GradeSection,
    string? RollNumber,
    string HomeAddress,
    string? Landmark,
    double? Latitude,
    double? Longitude,
    int SubscriptionPlanDays = 22,
    decimal Price = 2200
);

public record StudentDto(
    Guid Id,
    string FullName,
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    Guid AreaId,
    string AreaName,
    string GradeSection,
    string? RollNumber,
    string HomeAddress,
    string? Landmark,
    string QrCodeToken,
    bool IsActive,
    SubscriptionDto? ActiveSubscription,
    TodayDeliveryDto? TodayDelivery
);

public record SubscriptionDto(
    Guid Id,
    Guid StudentId,
    string PlanName,
    int TotalDays,
    int RemainingDays,
    string StartDate,
    string EndDate,
    string Status,
    decimal PricePaid,
    bool IsLowBalance
);

public record MarkAbsenceRequest(
    Guid StudentId,
    string AbsenceDate, // "YYYY-MM-DD"
    string? Reason
);

public record TodayDeliveryDto(
    Guid Id,
    string Date,
    string Status,
    string? SchoolCrateLabel,
    DateTime? CollectedAt,
    DateTime? HubReceivedAt,
    DateTime? HubSortedAt,
    DateTime? SchoolDeliveredAt,
    string? FailureReason
);

public record RenewSubscriptionRequest(
    Guid StudentId,
    int TotalDays = 22,
    decimal Price = 2200,
    string PaymentMethod = "UPI",
    string TransactionReference = "TXN_ONLINE"
);

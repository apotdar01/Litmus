namespace TiffinService.BusinessEntities.DTOs;

public record RiderDto(
    Guid Id,
    Guid UserId,
    string FullName,
    string PhoneNumber,
    string? Email,
    string RiderType,
    string? VehicleNumber,
    string? DrivingLicenseNumber,
    Guid? PreferredCityId,
    string? PreferredCityName,
    bool IsAvailable,
    List<AreaDto> AssignedAreas
);

public record AssignRiderAreaRequest(
    Guid RiderId,
    List<Guid> AreaIds
);

public record RiderPickupItemDto(
    Guid DeliveryId,
    Guid StudentId,
    string StudentName,
    string GradeSection,
    string SchoolName,
    string SchoolCode,
    string HomeAddress,
    string? Landmark,
    string ParentName,
    string ParentPhone,
    double? Latitude,
    double? Longitude,
    string Status,
    string QrCodeToken
);

public record ScanPickupRequest(
    string QrCodeToken,
    Guid RiderId,
    double? Latitude,
    double? Longitude
);

public record ReportPickupFailedRequest(
    Guid DeliveryId,
    Guid RiderId,
    string Reason
);

public record HubInwardRequest(
    Guid HubId,
    Guid RiderId,
    List<Guid> DeliveryIds
);

public record HubSegregateScanRequest(
    Guid HubId,
    string QrCodeToken
);

public record HubSegregateResultDto(
    bool Success,
    string Message,
    Guid? DeliveryId,
    string? StudentName,
    string? SchoolName,
    string? SchoolCode,
    string? GradeSection,
    string? SchoolCrateLabel,
    string? DropLocation,
    int TotalSortedForSchoolToday
);

public record HubSchoolSummaryDto(
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    int TotalExpected,
    int AtHub,
    int Sorted,
    int Delivered
);

public record SchoolDeliveryDispatchDto(
    Guid SchoolId,
    string SchoolName,
    string SchoolCode,
    string DropLocation,
    int ReadyTiffinsCount,
    List<SchoolTiffinItemDto> Tiffins
);

public record SchoolTiffinItemDto(
    Guid DeliveryId,
    string StudentName,
    string GradeSection,
    string Status
);

public record ConfirmSchoolDeliveryRequest(
    Guid SchoolId,
    Guid RiderId,
    string? ReceivedByPersonName,
    string? Notes
);

public record OperationsDashboardStatsDto(
    string Date,
    int TotalActiveStudents,
    int TotalScheduledToday,
    int TotalAbsentToday,
    int TotalCollectedFromHome,
    int TotalAtCollectionHub,
    int TotalSortedForSchool,
    int TotalDeliveredToSchool,
    int TotalPendingPickups,
    int SubscriptionsExpiringSoonCount
);

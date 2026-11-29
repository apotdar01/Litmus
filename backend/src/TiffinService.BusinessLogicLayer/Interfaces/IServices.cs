using TiffinService.BusinessEntities.DTOs;
using TiffinService.DataEntities.Entities;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user, Guid? profileId);
}

public interface IQrService
{
    string GenerateQrToken(Guid studentId);
    bool ValidateQrToken(string qrInput, out Guid studentId, out string token);
}

public interface INotificationService
{
    Task SendLowBalanceAlertAsync(Guid subscriptionId, string parentPhone, string studentName, int remainingDays);
    Task SendDeliveryUpdateAsync(Guid studentId, string status, string message);
}

public interface IAuthService
{
    Task<ServiceResult<AuthResponse>> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthResponse>> RegisterParentAsync(RegisterParentRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<AuthResponse>> RegisterRiderAsync(RegisterRiderRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<UserDto>> GetMeAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface IMasterService
{
    Task<List<CityDto>> GetCitiesAsync(CancellationToken cancellationToken = default);
    Task<CityDto> CreateCityAsync(CreateCityRequest request, CancellationToken cancellationToken = default);
    Task<List<AreaDto>> GetAreasAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<AreaDto>> CreateAreaAsync(CreateAreaRequest request, CancellationToken cancellationToken = default);
    Task<List<SchoolDto>> GetSchoolsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<SchoolDto>> CreateSchoolAsync(CreateSchoolRequest request, CancellationToken cancellationToken = default);
    Task<List<HubDto>> GetHubsAsync(Guid? cityId, CancellationToken cancellationToken = default);
    Task<ServiceResult<HubDto>> CreateHubAsync(CreateHubRequest request, CancellationToken cancellationToken = default);
}

public interface IParentService
{
    Task<List<StudentDto>> GetStudentsAsync(Guid parentId, CancellationToken cancellationToken = default);
    Task<ServiceResult<StudentDto>> RegisterStudentAsync(Guid parentId, RegisterStudentRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> MarkAbsenceAsync(MarkAbsenceRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> RenewSubscriptionAsync(RenewSubscriptionRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<byte[]>> GetQrBadgePngAsync(Guid studentId, CancellationToken cancellationToken = default);
}

public interface IRiderService
{
    Task<List<RiderDto>> GetRidersAsync(CancellationToken cancellationToken = default);
    Task AssignAreasAsync(AssignRiderAreaRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> ReportPickupFailedAsync(ReportPickupFailedRequest request, CancellationToken cancellationToken = default);
    Task<List<SchoolDeliveryDispatchDto>> GetSchoolDispatchesAsync(CancellationToken cancellationToken = default);
}

public interface IHubService
{
    Task<List<HubSchoolSummaryDto>> GetHubSummaryAsync(Guid hubId, CancellationToken cancellationToken = default);
}

public interface IManifestService
{
    Task<int> GenerateDailyManifestAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<List<RiderPickupItemDto>> GetRiderPickupManifestAsync(Guid riderId, DateOnly date, CancellationToken cancellationToken = default);
    Task<HubSegregateResultDto> ProcessHubSegregationScanAsync(Guid hubId, string qrToken, CancellationToken cancellationToken = default);
    Task<bool> RecordPickupScanAsync(string qrToken, Guid riderId, double? lat, double? lng, CancellationToken cancellationToken = default);
    Task<bool> RecordHubInwardAsync(Guid hubId, Guid riderId, List<Guid> deliveryIds, CancellationToken cancellationToken = default);
    Task<bool> ConfirmSchoolDeliveryAsync(Guid schoolId, Guid riderId, string? receiverName, string? notes, CancellationToken cancellationToken = default);
    Task<OperationsDashboardStatsDto> GetDashboardStatsAsync(DateOnly date, CancellationToken cancellationToken = default);
}

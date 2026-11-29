using TiffinService.Application.DTOs;
using TiffinService.Domain.Entities;

namespace TiffinService.Application.Interfaces;

public interface ITokenService
{
    string GenerateJwtToken(User user, Guid? profileId);
}

public interface IQrService
{
    string GenerateQrToken(Guid studentId);
    bool ValidateQrToken(string qrInput, out Guid studentId, out string token);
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

public interface INotificationService
{
    Task SendLowBalanceAlertAsync(Guid subscriptionId, string parentPhone, string studentName, int remainingDays);
    Task SendDeliveryUpdateAsync(Guid studentId, string status, string message);
}

using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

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

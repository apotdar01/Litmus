using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IRiderService
{
    Task<List<RiderDto>> GetRidersAsync(CancellationToken cancellationToken = default);
    Task AssignAreasAsync(AssignRiderAreaRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> ReportPickupFailedAsync(ReportPickupFailedRequest request, CancellationToken cancellationToken = default);
    Task<List<SchoolDeliveryDispatchDto>> GetSchoolDispatchesAsync(CancellationToken cancellationToken = default);
}

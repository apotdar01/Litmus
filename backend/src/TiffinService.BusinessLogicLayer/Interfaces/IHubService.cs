using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IHubService
{
    Task<List<HubSchoolSummaryDto>> GetHubSummaryAsync(Guid hubId, CancellationToken cancellationToken = default);
}

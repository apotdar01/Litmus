using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class HubService : IHubService
{
    private readonly IUnitOfWork _unitOfWork;

    public HubService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<HubSchoolSummaryDto>> GetHubSummaryAsync(Guid hubId, CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var deliveries = await _unitOfWork.Deliveries.GetByDateAsync(today, includeStudentAndSchool: true, cancellationToken);

        return deliveries
            .GroupBy(d => new { d.Student.School.Id, d.Student.School.Name, d.Student.School.Code })
            .Select(g => new HubSchoolSummaryDto(
                SchoolId: g.Key.Id,
                SchoolName: g.Key.Name,
                SchoolCode: g.Key.Code,
                TotalExpected: g.Count(d => d.Status != DailyTiffinStatus.AbsentByParent),
                AtHub: g.Count(d => d.Status == DailyTiffinStatus.AtCollectionHub),
                Sorted: g.Count(d => d.Status == DailyTiffinStatus.SortedForSchool),
                Delivered: g.Count(d => d.Status == DailyTiffinStatus.DeliveredToSchool)
            ))
            .ToList();
    }
}

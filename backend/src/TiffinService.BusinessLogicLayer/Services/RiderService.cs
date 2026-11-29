using TiffinService.BusinessEntities.DTOs;
using TiffinService.BusinessEntities.Mappings;
using TiffinService.BusinessLogicLayer.Interfaces;
using TiffinService.DataEntities;
using TiffinService.DataEntities.Entities;
using TiffinService.RepositoryLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class RiderService : IRiderService
{
    private readonly IUnitOfWork _unitOfWork;

    public RiderService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<List<RiderDto>> GetRidersAsync(CancellationToken cancellationToken = default)
    {
        var riders = await _unitOfWork.Riders.GetAllWithUserAndAreasAsync(cancellationToken);
        return riders.Select(r => r.ToDto()).ToList();
    }

    public async Task AssignAreasAsync(AssignRiderAreaRequest request, CancellationToken cancellationToken = default)
    {
        var existing = await _unitOfWork.Riders.GetRiderAreasAsync(request.RiderId, cancellationToken);
        _unitOfWork.Riders.RemoveRiderAreas(existing);

        foreach (var areaId in request.AreaIds)
        {
            await _unitOfWork.Riders.AddRiderAreaAsync(new RiderArea
            {
                Id = Guid.NewGuid(),
                RiderId = request.RiderId,
                AreaId = areaId
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<ServiceResult<string>> ReportPickupFailedAsync(ReportPickupFailedRequest request, CancellationToken cancellationToken = default)
    {
        var delivery = await _unitOfWork.Deliveries.GetByIdAsync(request.DeliveryId, cancellationToken);
        if (delivery == null)
            return ServiceResult<string>.NotFound();

        delivery.Status = DailyTiffinStatus.PickupFailed;
        delivery.NotesOrFailureReason = request.Reason;
        delivery.CollectionRiderId = request.RiderId;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ServiceResult<string>.Ok("Pickup exception recorded.");
    }

    public async Task<List<SchoolDeliveryDispatchDto>> GetSchoolDispatchesAsync(CancellationToken cancellationToken = default)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var readyDeliveries = await _unitOfWork.Deliveries.GetReadyForSchoolDispatchAsync(today, cancellationToken);

        return readyDeliveries
            .GroupBy(d => d.Student.School)
            .Select(g => g.ToSchoolDispatchDto())
            .ToList();
    }
}

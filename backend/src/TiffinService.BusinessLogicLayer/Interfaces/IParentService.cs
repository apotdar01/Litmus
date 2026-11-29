using TiffinService.BusinessEntities.DTOs;

namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IParentService
{
    Task<List<StudentDto>> GetStudentsAsync(Guid parentId, CancellationToken cancellationToken = default);
    Task<ServiceResult<StudentDto>> RegisterStudentAsync(Guid parentId, RegisterStudentRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> MarkAbsenceAsync(MarkAbsenceRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<string>> RenewSubscriptionAsync(RenewSubscriptionRequest request, CancellationToken cancellationToken = default);
    Task<ServiceResult<byte[]>> GetQrBadgePngAsync(Guid studentId, CancellationToken cancellationToken = default);
}

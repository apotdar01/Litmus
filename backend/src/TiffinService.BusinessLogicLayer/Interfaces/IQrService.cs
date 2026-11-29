namespace TiffinService.BusinessLogicLayer.Interfaces;

public interface IQrService
{
    string GenerateQrToken(Guid studentId);
    bool ValidateQrToken(string qrInput, out Guid studentId, out string token);
}

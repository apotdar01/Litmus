using System.Security.Cryptography;
using System.Text;
using TiffinService.BusinessLogicLayer.Interfaces;

namespace TiffinService.BusinessLogicLayer.Services;

public class QrService : IQrService
{
    private const string SecretSalt = "TiffinL0g1st1cs$SecretK3y#2026";

    public string GenerateQrToken(Guid studentId)
    {
        var raw = $"{studentId}:{DateTime.UtcNow.Ticks}:{SecretSalt}";
        using var sha = SHA256.Create();
        var hash = Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(raw)))[..12];
        return $"TIF_{studentId:N}_{hash}";
    }

    public bool ValidateQrToken(string qrInput, out Guid studentId, out string token)
    {
        studentId = Guid.Empty;
        token = qrInput.Trim();

        if (string.IsNullOrWhiteSpace(token))
            return false;

        // If formatted as TIF_{GuidN}_{hash}
        if (token.StartsWith("TIF_"))
        {
            var parts = token.Split('_');
            if (parts.Length >= 2 && Guid.TryParse(parts[1], out studentId))
            {
                return true;
            }
        }
        else if (Guid.TryParse(token, out studentId))
        {
            return true;
        }

        return false;
    }
}

using HiveQ.Core.Record.AuthentificationRecord;
using HiveQ.Core.Domain.Entite;
using System.Security.Claims;

namespace HiveQ.Core.Interfaces.IAuthentication
{
    public interface ITokenService
    {
        AuthResponseDTO GenerateTokens(User user);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
        string GenerateRefreshToken();
    }
}
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Examen.ApplicationCore.Domain.Entite;
using System.Security.Claims;

namespace Asteel.ApplicationCore.Interfaces.IAuthentication
{
    public interface ITokenService
    {
        AuthResponseDTO GenerateTokens(User user);
        ClaimsPrincipal GetPrincipalFromExpiredToken(string token);
        string GenerateRefreshToken();
    }
}
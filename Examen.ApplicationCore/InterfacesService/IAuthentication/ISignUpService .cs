
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using System.Security.Claims;


namespace Asteel.ApplicationCore.Interfaces.IAuthentication
{
    public interface ISignUpService
    {
        Task<bool> SignUpAsync(SignUpDto dto);
        // Task<bool> SignUpByUserAsync(SignUpDto dto, int UserMatricule);
        Task<bool> SignUpByUserAsync(SignUpDto dto, ClaimsPrincipal userPrincipal);
    }
}

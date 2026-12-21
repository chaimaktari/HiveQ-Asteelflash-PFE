
using HiveQ.Core.Record.AuthentificationRecord;
using System.Security.Claims;


namespace HiveQ.Core.Interfaces.IAuthentication
{
    public interface ISignUpService
    {
        Task<bool> SignUpAsync(SignUpDto dto);
        // Task<bool> SignUpByUserAsync(SignUpDto dto, int UserMatricule);
        Task<bool> SignUpByUserAsync(SignUpDto dto, ClaimsPrincipal userPrincipal);
    }
}

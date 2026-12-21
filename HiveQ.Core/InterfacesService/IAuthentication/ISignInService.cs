using HiveQ.Core.Record.AuthentificationRecord;

namespace HiveQ.Core.Interfaces.IAuthentication
{
    public interface ISignInService
    {
        Task<AuthResponseDTO?> SignInAsync(SignInDto auth);
        Task LogoutAsync(string refreshToken);
        Task<bool> DeleteUserAsync(int matricule);
        Task<AuthResponseDTO?> RefreshTokenAsync(string refreshToken);



    }
}

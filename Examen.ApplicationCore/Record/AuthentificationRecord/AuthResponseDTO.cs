

namespace Asteel.ApplicationCore.Record.AuthentificationRecord
{
    // Pour la réponse d'authentification
    public record AuthResponseDTO(
        string Token,
        string RefreshToken,
        DateTime ExpirationTime
    );
}

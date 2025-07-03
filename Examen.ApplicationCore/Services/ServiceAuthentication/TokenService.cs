using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace Asteel.ApplicationCore.Services.ServiceAuthentication
{
    public class JwtService : ITokenService
    {
        private readonly IConfiguration _config;

        public JwtService(IConfiguration config)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            ValidateConfiguration();  // Valider la configuration
        }

        public string GenerateRefreshToken()
        {
            using (var hmac = new HMACSHA256())
            {
                byte[] timeBytes = BitConverter.GetBytes(DateTime.UtcNow.ToBinary());
                byte[] keyBytes = Encoding.UTF8.GetBytes(_config["Jwt:Key"]);
                byte[] refreshTokenBytes = hmac.ComputeHash(timeBytes.Concat(keyBytes).ToArray());
                return Convert.ToBase64String(refreshTokenBytes);
            }
        }

        // Génération de l'access token et du refresh token pour le sign-in
        public AuthResponseDTO GenerateTokens(User user)
        {
            var jwtKey = _config["Jwt:Key"];
            var issuer = _config["Jwt:ValidIssuer"];
            var audience = _config["Jwt:ValidAudience"];

            if (string.IsNullOrEmpty(jwtKey) || string.IsNullOrEmpty(issuer) || string.IsNullOrEmpty(audience))
            {
                throw new InvalidOperationException("Clé, Issuer ou Audience JWT non configurés.");
            }

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            // Ajouter le rôle de l'utilisateur dans les revendications
            var claims = new List<Claim>
{
    new Claim(JwtRegisteredClaimNames.Sub, user.Matricule.ToString()),
    new Claim(JwtRegisteredClaimNames.Email, user.Email),
    new Claim(ClaimTypes.Role, user.Role),
    new Claim("Nom", user.Nom),
    new Claim("Prenom", user.Prenom),
    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
};


            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(60),  // Expiration de l'access token
                signingCredentials: credentials
            );

            // Retourner le token d'accès et le refresh token
            return new AuthResponseDTO(
                new JwtSecurityTokenHandler().WriteToken(token),  // Sérialisation du JWT
                GenerateRefreshToken(),  // Génération du refresh token
                token.ValidTo  // Date d'expiration du token
            );
        }

        public ClaimsPrincipal GetPrincipalFromExpiredToken(string token)
        {
            throw new NotImplementedException();
        }

        // Validation de la configuration JWT
        private void ValidateConfiguration()
        {
            if (string.IsNullOrEmpty(_config["Jwt:Key"]))
                throw new InvalidOperationException("Clé JWT non configurée");

            if (string.IsNullOrEmpty(_config["Jwt:ValidIssuer"]))
                throw new InvalidOperationException("Issuer JWT non configuré");

            if (string.IsNullOrEmpty(_config["Jwt:ValidAudience"]))
                throw new InvalidOperationException("Audience JWT non configurée");
        }
    }
}
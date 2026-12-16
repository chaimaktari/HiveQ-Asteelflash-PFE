using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Asteel.ApplicationCore.Services.SingInService
{
    public class SignInService : ISignInService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SignInService(IUserRepository userRepository, ITokenService tokenService, IHttpContextAccessor httpContextAccessor)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _httpContextAccessor = httpContextAccessor;
        }



        // 🔑 Authentification utilisateur
        /*   public async Task<AuthResponseDTO> SignInAsync(SignInDto dto)
           {
               var user = await _userRepository.GetByMatriculeAsync(dto.Matricule);
               if (user == null || !VerifyPassword(dto.MotDePasse, user.MotDePasse))
               {
                   throw new UnauthorizedAccessException("Matricule ou mot de passe incorrect.");
               }

               var tokens = _tokenService.GenerateTokens(user);

               user.Token = tokens.Token;
               user.RefreshToken = tokens.RefreshToken;
               user.RefreshTokenExpiryTime = tokens.ExpirationTime;

               await _userRepository.UpdateAsync(user);

               return new AuthResponseDTO(tokens.Token, tokens.RefreshToken, tokens.ExpirationTime);
           } */
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<AuthResponseDTO> SignInAsync(SignInDto dto)
        {
            var user = await _userRepository.GetByMatriculeAsync(dto.Matricule);
            if (user == null || !VerifyPassword(dto.MotDePasse, user.MotDePasse))
                throw new UnauthorizedAccessException("Matricule ou mot de passe incorrect.");

            var tokens = _tokenService.GenerateTokens(user);

            user.Token = tokens.Token;
            user.RefreshToken = tokens.RefreshToken;
            user.RefreshTokenExpiryTime = tokens.ExpirationTime;
            await _userRepository.UpdateAsync(user);

            // 🔥 CRÉATION DES COOKIES JWT
            SetJwtCookies(tokens);

            return new AuthResponseDTO(tokens.Token, tokens.RefreshToken, tokens.ExpirationTime);
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        private void SetJwtCookies(AuthResponseDTO tokens)
        {
            var context = _httpContextAccessor.HttpContext!;
            context.Response.Cookies.Append("AccessToken", tokens.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = tokens.ExpirationTime
            });

            context.Response.Cookies.Append("RefreshToken", tokens.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(7)
            });
        }


        // 🔒 Vérification mot de passe (BCrypt ou SHA-256)
        private bool VerifyPassword(string enteredPassword, string storedHashedPassword)
        {
            if (storedHashedPassword.StartsWith("$2a$") || storedHashedPassword.StartsWith("$2b$"))
            {
                return BCrypt.Net.BCrypt.Verify(enteredPassword, storedHashedPassword);
            }

            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(enteredPassword));
            var hashedPassword = Convert.ToBase64String(hashedBytes);
            return hashedPassword == storedHashedPassword;
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<AuthResponseDTO?> RefreshTokenAsync(string refreshToken)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return null;

            var newTokens = _tokenService.GenerateTokens(user);

            user.Token = newTokens.Token;
            user.RefreshToken = newTokens.RefreshToken;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
            await _userRepository.UpdateAsync(user);

            // 🔥 MAJ COOKIES JWT après Refresh
            SetJwtCookies(newTokens);

            return new AuthResponseDTO(newTokens.Token, newTokens.RefreshToken, newTokens.ExpirationTime);
        }




        // 🔓 Déconnexion
        public async Task LogoutAsync(string refreshToken)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);
            if (user != null)
            {
                user.Token = null;
                user.RefreshToken = null;
                user.RefreshTokenExpiryTime = null;

                await _userRepository.UpdateAsync(user);
            }
        }

        // ❌ Suppression utilisateur
        public async Task<bool> DeleteUserAsync(int matricule)
        {
            var user = await _userRepository.GetByMatriculeAsync(matricule);
            if (user == null)
                return false;

            await _userRepository.DeleteAsync(user);
            return true;
        }

        // 🔄 Changement du mot de passe via token (depuis le cookie)
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            if (changePasswordDto == null || string.IsNullOrWhiteSpace(changePasswordDto.NewPassword))
                return new BadRequestObjectResult("Mot de passe manquant.");

            // 🔐 Vérif complexité
            if (changePasswordDto.NewPassword.Length < 8 ||
                !changePasswordDto.NewPassword.Any(char.IsDigit) ||
                !changePasswordDto.NewPassword.Any(char.IsLetter))
            {
                return new BadRequestObjectResult("Le mot de passe doit contenir au moins 8 caractères, une lettre et un chiffre.");
            }

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["reset_token"];
            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("❌ Token manquant dans les cookies.");
                return new UnauthorizedObjectResult("Token manquant ou expiré.");
            }

            var user = await _userRepository.FindByToken(token);
            if (user == null)
            {
                Console.WriteLine("❌ Aucun utilisateur associé à ce token.");
                return new BadRequestObjectResult("Lien invalide.");
            }

            if (!user.RefreshTokenExpiryTime.HasValue || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                Console.WriteLine("⚠️ Token expiré.");
                return new BadRequestObjectResult("Lien de réinitialisation expiré.");
            }

            user.MotDePasse = HashPassword(changePasswordDto.NewPassword);
            user.Token = null;
            user.RefreshTokenExpiryTime = null;

            await _userRepository.UpdateUser(user);

            // 🔥 Suppression du cookie côté navigateur
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("reset_token");

            Console.WriteLine("✅ Mot de passe changé avec succès.");
            return new OkObjectResult("Mot de passe réinitialisé avec succès !");
        }


        // 🔐 Hash mot de passe avec BCrypt
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /*
        public async Task<AuthResponseDTO?> RefreshTokenAsync(string refreshToken)
        {
            var user = await _userRepository.GetByRefreshTokenAsync(refreshToken);
            if (user == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                return null;

            var tokens = _tokenService.GenerateTokens(user);
            user.Token = tokens.Token;
            user.RefreshToken = tokens.RefreshToken;
            user.RefreshTokenExpiryTime = tokens.ExpirationTime;

            await _userRepository.UpdateAsync(user);

            return tokens;
        }

        */

    }
}

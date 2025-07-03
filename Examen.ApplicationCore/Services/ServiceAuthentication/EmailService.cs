using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Mvc;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Microsoft.AspNetCore.Http;

namespace Asteel.ApplicationCore.Services.SingInService
{
    public class EmailService : IEmailService
    {
        private readonly IEmailSender _emailSender;
        private readonly IUserRepository _userRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public EmailService(IEmailSender emailSender, IUserRepository userRepo, IHttpContextAccessor httpContextAccessor)
        {
            _emailSender = emailSender;
            _userRepository = userRepo;
            _httpContextAccessor = httpContextAccessor;
        }

        // 📩 Envoi du lien de réinitialisation
        public async Task<IActionResult> ForgetPassword(ForgetPasswordDto forgetPassword)
        {
            if (forgetPassword == null || string.IsNullOrEmpty(forgetPassword.Email))
                return new BadRequestObjectResult("Requête invalide.");

            var user = await _userRepository.FindByEmail(forgetPassword.Email);
            if (user == null)
                return new BadRequestObjectResult("Utilisateur non trouvé.");

            Console.WriteLine($"📝 Utilisateur trouvé (matricule : {user.Matricule})");

            var token = GeneratePasswordResetToken();
            user.Token = token;
            user.RefreshTokenExpiryTime = DateTime.UtcNow.AddMinutes(15);

            await _userRepository.UpdateUser(user);

            Console.WriteLine($"📌 Token généré : {token}");
            Console.WriteLine($"⏳ Expiration à : {user.RefreshTokenExpiryTime}");

            var frontendUrl = "https://localhost:7176";
            var redirectLink = $"{frontendUrl}/auth/NewPassword?token={token}";

            var message = new Message(
                new List<string> { user.Email },
                "Réinitialisation du mot de passe",
                $"Cliquez sur ce lien pour réinitialiser votre mot de passe : " +
                $"<a href=\"{redirectLink}\">{redirectLink}</a><br>Ce lien expirera dans 15 minutes.",
                null
            );

            await _emailSender.SendEmail(message);
            return new OkResult();
        }

        // 🔄 Réinitialisation du mot de passe avec token
        public async Task<IActionResult> ChangePassword(ChangePasswordDto changePasswordDto)
        {
            if (changePasswordDto == null ||
                string.IsNullOrEmpty(changePasswordDto.NewPassword) ||
                string.IsNullOrEmpty(changePasswordDto.ConfirmPassword))
            {
                return new BadRequestObjectResult("Veuillez remplir tous les champs.");
            }

            if (changePasswordDto.NewPassword != changePasswordDto.ConfirmPassword)
            {
                return new BadRequestObjectResult("Les mots de passe ne correspondent pas.");
            }

            // Vérification de la complexité minimale du mot de passe
            if (changePasswordDto.NewPassword.Length < 5 ||
                !changePasswordDto.NewPassword.Any(char.IsDigit) ||
                !changePasswordDto.NewPassword.Any(char.IsLetter))
            {
                return new BadRequestObjectResult("Le mot de passe doit contenir au moins 8 caractères, une lettre et un chiffre.");
            }

            var token = _httpContextAccessor.HttpContext?.Request.Cookies["reset_token"];

            if (string.IsNullOrWhiteSpace(token))
            {
                Console.WriteLine("❌ Token manquant ou expiré (cookie vide)");
                return new UnauthorizedObjectResult("Token manquant ou expiré");
            }

            var user = await _userRepository.FindByToken(token);
            if (user == null)
            {
                Console.WriteLine("❌ Aucun utilisateur associé à ce token.");
                return new BadRequestObjectResult("Lien invalide.");
            }

            if (user.RefreshTokenExpiryTime == null || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
            {
                Console.WriteLine("⚠️ Token expiré.");
                return new BadRequestObjectResult("Token expiré.");
            }

            user.MotDePasse = HashPassword(changePasswordDto.NewPassword);
            user.Token = null;
            user.RefreshTokenExpiryTime = null;

            await _userRepository.UpdateUser(user);
            var cookies = _httpContextAccessor.HttpContext?.Request.Cookies;
            Console.WriteLine("🔍 Cookies reçus :");
            foreach (var cookie in cookies)
            {
                Console.WriteLine($"- {cookie.Key} = {cookie.Value}");
            }


            // 🔥 Suppression du cookie
            _httpContextAccessor.HttpContext?.Response.Cookies.Delete("reset_token");

            Console.WriteLine("✅ Mot de passe changé avec succès.");
            return new OkObjectResult("Mot de passe réinitialisé avec succès !");
        }


        // 🔐 Token aléatoire
        private string GeneratePasswordResetToken()
        {
            return Guid.NewGuid().ToString();
        }

        // 🔐 Hash sécurisé du mot de passe
        private string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }
    }
}

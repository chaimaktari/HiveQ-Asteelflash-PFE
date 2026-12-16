using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Asteel.ApplicationCore.Repository;
using System.Security.Claims;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Examen.Infrastructure.Repository;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace Asteel.Examen.WEB.Controllers
{
   // [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly ISignUpService _signUpService;
        private readonly ISignInService _signInService;
        private readonly IEmailService _emailService;
        private readonly IUserRepository _userRepository;

        public AuthController(ISignUpService signUpService, ISignInService signInService, IEmailService? emailService, IUserRepository userRepository)
        {
            _signUpService = signUpService;
            _signInService = signInService;
            _emailService = emailService;
            _userRepository = userRepository;

        }

        [HttpPost("signup")]
        public async Task<IActionResult> SignUp([FromBody] SignUpDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var success = await _signUpService.SignUpAsync(dto);
                if (!success)
                {
                    return BadRequest(new { message = "Matricule déjà utilisé ou erreur d'inscription." });
                }
                return Ok(new { message = "Utilisateur inscrit avec succès." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // add user by admin

        [Authorize(Roles = "ADMIN,ING_QUALITE,ING_PROD")]
        [HttpPost("ajouter")]
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        public async Task<IActionResult> AjouterUtilisateur([FromBody] SignUpDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var success = await _signUpService.SignUpByUserAsync(dto, User); // 👉 on passe User directement

                if (!success)
                    return BadRequest(new { message = "Erreur lors de l'ajout de l'utilisateur." });

                return Ok(new { message = "✅ Utilisateur ajouté avec succès." });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(); // 403
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message }); // ex: matricule déjà utilisé
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur interne : " + ex.Message });
            }
        }



        [HttpPost("signin")]
        public async Task<IActionResult> SignIn([FromBody] SignInDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // 🔐 Authentification via le service
                var authResponse = await _signInService.SignInAsync(dto);

                // 🍪 Cookie pour AccessToken (durée courte, ex : 60 min)
                var accessTokenOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = authResponse.ExpirationTime // ex: DateTime.UtcNow.AddMinutes(60)
                };

                // 🍪 Cookie pour RefreshToken (durée plus longue, ex : 7 jours)
                var refreshTokenOptions = new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.Strict,
                    Expires = DateTime.UtcNow.AddDays(7)
                };

                // ⬇️ Stockage des tokens dans les cookies
                Response.Cookies.Append("AccessToken", authResponse.Token, accessTokenOptions);
                Response.Cookies.Append("RefreshToken", authResponse.RefreshToken, refreshTokenOptions);

                // 👤 Récupération des infos utilisateur pour réponse frontend
                var user = await _userRepository.GetByMatriculeAsync(dto.Matricule);
                if (user == null)
                    return NotFound(new { message = "Utilisateur non trouvé." });

                var userInfo = new UserInfoResponseDTO(
                    user.Matricule,
                    user.Email,
                    user.Nom,
                    user.Prenom,
                    user.Role
                );

                return Ok(userInfo);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"❌ Échec de l'authentification : {ex.Message}" });
            }
        }



        [Authorize(Policy = "JwtPolicy")]
        //[Authorize]
        [HttpPost("logout")]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // Récupérer le RefreshToken depuis les cookies
                if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken) || string.IsNullOrEmpty(refreshToken))
                {
                    return BadRequest(new { message = "Aucun token trouvé dans les cookies." });
                }

                // Déconnecter l'utilisateur en fonction du refresh token
                await _signInService.LogoutAsync(refreshToken);

                // Supprimer les cookies
                Response.Cookies.Delete("AccessToken");
                Response.Cookies.Delete("RefreshToken");

                return Ok(new { message = "Déconnexion réussie !" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
   
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
       // [Authorize(Roles = "ADMIN")]
        [HttpDelete("delete/{matricule}")]
        [Authorize] // Vérifie simplement que l'utilisateur est connecté
        public async Task<IActionResult> DeleteUser(int matricule)
        {
            if (!User.Identity.IsAuthenticated)
                return Unauthorized(new { message = "Utilisateur non connecté." });

            if (matricule <= 0)
                return BadRequest(new { message = "Matricule invalide." });

            try
            {
                var success = await _signInService.DeleteUserAsync(matricule);
                if (!success)
                    return NotFound(new { message = "Utilisateur non trouvé." });

                return Ok(new { message = "Utilisateur supprimé avec succès." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur serveur.", error = ex.Message });
            }
        }

        [HttpPost("forgetpassword")]
        public async Task<IActionResult> ForgetPassword([FromBody] ForgetPasswordDto forgetPasswordDto)
        {
            if (forgetPasswordDto == null)
                return BadRequest("Request cannot be null");

            var result = await _emailService.ForgetPassword(forgetPasswordDto);

            if (result is OkResult)
                return Ok("Password reset email sent successfully");

            return BadRequest("An error occurred while processing your request");
        }

        [HttpPut("change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto changePasswordDto)
        {
            var result = await _emailService.ChangePassword(changePasswordDto);

            return result;
        }
        /* [HttpPost("refresh")]
         public async Task<IActionResult> RefreshToken()
         {
             if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken) || string.IsNullOrEmpty(refreshToken))
                 return BadRequest(new { message = "Token manquant." });

             var authResponse = await _signInService.RefreshTokenAsync(refreshToken);
             if (authResponse == null)
                 return Unauthorized(new { message = "Token invalide ou expiré." });

             // Réécrire les cookies
             Response.Cookies.Append("AccessToken", authResponse.Token, new CookieOptions
             {
                 HttpOnly = true,
                 Secure = true,
                 SameSite = SameSiteMode.Strict,
                 Expires = authResponse.ExpirationTime
             });

             Response.Cookies.Append("RefreshToken", authResponse.RefreshToken, new CookieOptions
             {
                 HttpOnly = true,
                 Secure = true,
                 SameSite = SameSiteMode.Strict,
                 Expires = DateTime.UtcNow.AddDays(7)
             });

             return Ok("✅ Token rafraîchi !");
         }
         */

        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken()
        {
            if (!Request.Cookies.TryGetValue("RefreshToken", out var refreshToken) || string.IsNullOrWhiteSpace(refreshToken))
                return BadRequest(new { message = "❌ Refresh token manquant." });

            var authResponse = await _signInService.RefreshTokenAsync(refreshToken);

            if (authResponse == null)
                return Unauthorized(new { message = "❌ Refresh token expiré ou invalide." });

            Response.Cookies.Append("AccessToken", authResponse.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = authResponse.ExpirationTime
            });

            Response.Cookies.Append("RefreshToken", authResponse.RefreshToken, new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(20)
            });

            return Ok("✅ Token rafraîchi !");
        }



    }




}





using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace Examen.WEB.Pages.Auth
{
    public class NewPasswordModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public NewPasswordModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public string ConfirmPassword { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet(string token)
        {
            if (!string.IsNullOrEmpty(token))
            {
                Console.WriteLine("✅ Token reçu depuis l'URL : " + token);

                Response.Cookies.Append("reset_token", token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true, // Important en HTTPS
                    SameSite = SameSiteMode.None, // Autorise les requêtes cross-origin
                    Expires = DateTimeOffset.UtcNow.AddMinutes(15)
                });
            }
            else
            {
                Console.WriteLine("❌ Aucun token reçu !");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var token = Request.Cookies["reset_token"];

            if (string.IsNullOrEmpty(token))
            {
                Error = "Lien invalide ou expiré.";
                return Page();
            }

            if (Password != ConfirmPassword)
            {
                Error = "Les mots de passe ne correspondent pas.";
                return Page();
            }

            var client = _clientFactory.CreateClient("WithCookies");
            var dto = new ChangePasswordDto(Password, ConfirmPassword);

            var response = await client.PutAsJsonAsync("https://localhost:7176/api/auth/change-password", dto);

            if (response.IsSuccessStatusCode)
            {
                Message = "Mot de passe changé avec succès !";
                Response.Cookies.Delete("reset_token");
                return Page();
            }

            var rawResponse = await response.Content.ReadAsStringAsync();

            try
            {
                var result = JsonSerializer.Deserialize<ApiError>(rawResponse, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                Error = result?.Message ?? "Erreur lors du changement du mot de passe.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur de parsing JSON : {ex.Message}");
                Console.WriteLine($"💬 Réponse brute : {rawResponse}");
                Error = "Erreur inconnue côté serveur : " + rawResponse;
            }

            return Page();
        }

        public class ApiError
        {
            public string Message { get; set; }
        }
    }
}

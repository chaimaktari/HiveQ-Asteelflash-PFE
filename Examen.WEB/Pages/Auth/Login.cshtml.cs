using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace Examen.WEB.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public LoginModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public SignInDto LoginData { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = _clientFactory.CreateClient("WithCookies");

            try
            {
                var content = JsonContent.Create(LoginData);
                var response = await client.PostAsync("https://localhost:7176/api/auth/signin", content);

                var raw = await response.Content.ReadAsStringAsync();
                Console.WriteLine("🔎 Réponse brute : " + raw);

                if (response.IsSuccessStatusCode)
                {
                    var result = await response.Content.ReadFromJsonAsync<UserInfoResponseDTO>();

                    if (result == null)
                    {
                        Error = "⚠️ La réponse ne peut pas être lue correctement (result est null).";
                        return Page();
                    }

                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.NameIdentifier, result.Matricule.ToString()),
                        new Claim(ClaimTypes.Email, result.Email),
                        new Claim("Nom", result.Nom),
                        new Claim("Prenom", result.Prenom),
                        new Claim(ClaimTypes.Role, result.Role)
                    };

                    var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                    var principal = new ClaimsPrincipal(identity);

                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                    return result.Role switch
                    {
                        "ADMIN" or "ING_QUALITE" => RedirectToPage("/FrontOffice/Acceuil"),
                        "TECHNICIENNE" => RedirectToPage("/FrontOffice/Acceuil"),
                        "CONTROLEUR" => RedirectToPage("/Controleur/Index"),
                        _ => RedirectToPage("/Erreur/RoleNonAutorise")
                    };
                }

                var errorResult = await response.Content.ReadFromJsonAsync<ApiError>();
                Error = errorResult?.Message ?? "Échec de la connexion.";
            }
            catch (Exception ex)
            {
                Error = "Erreur côté client : " + ex.Message;
            }

            return Page();
        }

        public class ApiError
        {
            public string Message { get; set; }
        }
    }
}
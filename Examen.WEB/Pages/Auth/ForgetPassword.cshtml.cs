using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Asteel.ApplicationCore.Record.AuthentificationRecord;

namespace Examen.WEB.Pages.Auth
{
    public class ResetPasswordModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public ResetPasswordModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public string Email { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(Email))
            {
                Error = "Veuillez entrer votre adresse e-mail.";
                return Page();
            }

            var client = _clientFactory.CreateClient();
            var response = await client.PostAsJsonAsync("https://localhost:7176/api/auth/forgetpassword", new ForgetPasswordDto { Email = Email });

            if (response.IsSuccessStatusCode)
            {
                Message = "Un lien de réinitialisation a été envoyé à votre adresse e-mail.";
                return Page();
            }

            var result = await response.Content.ReadFromJsonAsync<ApiError>();
            Error = result?.Message ?? "Erreur lors de l'envoi de l'e-mail.";
            return Page();
        }

        public class ApiError
        {
            public string Message { get; set; }
        }
    }
}

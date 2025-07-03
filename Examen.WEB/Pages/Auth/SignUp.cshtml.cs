using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Asteel.ApplicationCore.Record.AuthentificationRecord;

namespace Examen.WEB.Pages.Auth
{
    public class SignupModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public SignupModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public SignUpDto? SignupData { get; set; }

        public string? Message { get; set; }
        public string? Error { get; set; }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var client = _clientFactory.CreateClient();

            try
            {
                var content = JsonContent.Create(SignupData);
                var response = await client.PostAsync("https://localhost:7176/api/auth/signup", content);

                if (response.IsSuccessStatusCode)
                {
                    Message = "Inscription réussie ! Vous pouvez maintenant vous connecter.";
                    return Page(); // ✅ On reste sur la page au lieu de rediriger
                }

                var result = await response.Content.ReadFromJsonAsync<ApiError>();
                Error = result?.Message ?? "Erreur lors de l'inscription.";
            }
            catch (Exception ex)
            {
                Error = "Erreur côté client : " + ex.Message;
            }

            return Page();
        }

        public class ApiError
        {
            public string? Message { get; set; }
        }
    }
}

using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Json;

namespace Examen.WEB.Pages.Production
{
    public class AjouterDefautModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AjouterDefautModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(RefProduit))
                return NotFound("Référence produit manquante");

            return Page();
        }

        [BindProperty]
        public List<AddDefautDetecteDto> Defauts { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? RefProduit { get; set; }

        public List<string> Typologies => TypologieDefaut.Liste;

        public async Task<IActionResult> OnPostAsync()
        {
            var httpClient = _httpClientFactory.CreateClient();
            var response = await httpClient.PostAsJsonAsync($"/api/EI/ajouter/{RefProduit}", Defauts);

            if (response.IsSuccessStatusCode)
            {
                TempData["Success"] = "Défauts enregistrés avec succès.";
                return RedirectToPage("/Success");
            }

            var error = await response.Content.ReadAsStringAsync();
            ModelState.AddModelError(string.Empty, $"Erreur API : {error}");
            return Page();
        }
    }
}

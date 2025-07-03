using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using System.Net.Http.Json;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class VppModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IVppService _vppService;

        public VppModel(IHttpClientFactory clientFactory, IVppService vppService)
        {
            _clientFactory = clientFactory;
            _vppService = vppService;
        }

        [BindProperty(SupportsGet = true)] public string RefProduit { get; set; } = string.Empty;
        [BindProperty] public string PartNumber { get; set; } = string.Empty;
        [BindProperty] public string Description { get; set; } = string.Empty;
        [BindProperty] public string Valeur { get; set; } = string.Empty;
        [BindProperty] public string Commentaire { get; set; } = string.Empty;
        [BindProperty] public string Test { get; set; } = string.Empty;

        public bool ShowPopup { get; set; } = false;
        public string? Message { get; set; }
        public bool RedirectToLaser { get; set; } = false;

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(RefProduit) || string.IsNullOrWhiteSpace(PartNumber))
            {
                ModelState.AddModelError("", "❌ Référence produit ou Part Number manquant.");
                return Page();
            }

            var client = _clientFactory.CreateClient("WithCookies");
            client.BaseAddress ??= new Uri("https://localhost:7176");

            var response = await client.PostAsJsonAsync($"/api/vpp/valider/{RefProduit}", new { partNumber = PartNumber });

            if (!response.IsSuccessStatusCode)
            {
                var erreur = await response.Content.ReadAsStringAsync();
                ModelState.AddModelError("", $"❌ Erreur de validation : {erreur}");
                return Page();
            }

            var resultat = await response.Content.ReadFromJsonAsync<PartNumberValidationResult>();
            if (resultat == null)
            {
                ModelState.AddModelError("", "❌ Erreur lors de la récupération des données.");
                return Page();
            }

            Description = resultat.Description;
            Test = resultat.Test;
            ShowPopup = true;
            return Page();
        }

        public async Task<IActionResult> OnPostAjouterValeurAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            if (string.IsNullOrWhiteSpace(RefProduit) || string.IsNullOrWhiteSpace(PartNumber))
            {
                ModelState.AddModelError("", "❌ Données incomplètes.");
                return Page();
            }

            // 💡 Si test est "RAS", ignorer la valeur saisie
            string valeurFinale = Test.ToLower() == "ras" ? "" : Valeur?.Trim();

            var (success, msg) = await _vppService.AjouterValeurEtCommentaireAsync(
                RefProduit,
                PartNumber,
                valeurFinale,
                Commentaire,
                Test
            );

            if (!success)
            {
                ModelState.AddModelError("", msg);
                return Page();
            }

            // ✅ Vérification si tout est complété
            var client = _clientFactory.CreateClient("WithCookies");
            client.BaseAddress ??= new Uri("https://localhost:7176");
            var response = await client.GetAsync($"/api/vpp/{RefProduit}/Complets");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<CompletCheckResponse>();
                if (result != null && result.complet)
                {
                    RedirectToLaser = true;
                    return Page();
                }
            }

            Message = msg;
            ShowPopup = false;
            PartNumber = string.Empty;
            Valeur = string.Empty;
            Commentaire = string.Empty;
            Test = string.Empty;
            return Page();
        }

        public class PartNumberValidationResult
        {
            public string Number { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string Test { get; set; } = string.Empty;
        }

        public class CompletCheckResponse
        {
            public bool success { get; set; }
            public bool complet { get; set; }
        }
    }
}

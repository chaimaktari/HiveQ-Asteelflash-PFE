using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using static Examen.WEB.Pages.Production.VppModel;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class LaserModel : PageModel
    {
        private readonly ILaserService _laserService;
        private readonly IHttpClientFactory _clientFactory;

        public LaserModel(ILaserService laserService, IHttpClientFactory clientFactory)
        {
            _laserService = laserService;
            _clientFactory = clientFactory;
        }

        [BindProperty(SupportsGet = true)] public string RefProduit { get; set; } = string.Empty;
        [BindProperty] public string Contenue { get; set; } = string.Empty;
        [BindProperty] public string? ImageBase64 { get; set; }

        public bool ShowCameraModal { get; set; } = false;
        public string? Message { get; set; }

        public void OnGet(string? refProduit)
        {
            RefProduit = refProduit ?? string.Empty;
        }

        public async Task<IActionResult> OnPostScanAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            var (success, message) = await _laserService.VerifierContenuLaserAsync(RefProduit, Contenue);
            if (!success)
            {
                ModelState.AddModelError("", message);
                return Page();
            }

            ShowCameraModal = true;
            return Page();
        }

        public async Task<IActionResult> OnPostEnregistrerAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            var (success, message) = await _laserService.AjouterLaser(RefProduit, Contenue, matricule, ImageBase64);
            if (!success)
            {
                ModelState.AddModelError("", message);
                return Page();
            }

            // Vérification si tous les lasers sont complets
            var client = _clientFactory.CreateClient("WithCookies");
            client.BaseAddress ??= new Uri("https://localhost:7176");
            var response = await client.GetAsync($"/api/laser/{RefProduit}/Complets");

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<CompletCheckResponse>();
                if (result != null && result.complet)
                {
                    Message = message + " ✅ Toutes les bobines ont été scannées.";
                    return Page(); // ➜ redirection frontend après modale
                }
            }

            // même si incomplet, on affiche juste le message
            Message = message;
            return Page();
        }
    }
}

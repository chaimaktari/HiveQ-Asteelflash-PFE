using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Net.Http.Headers;
using System.Linq;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class VppModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly IVppService _vppService;
        private readonly ILogger<VppModel> _logger;

        public VppModel(IHttpClientFactory clientFactory, IVppService vppService, ILogger<VppModel> logger)
        {
            _clientFactory = clientFactory;
            _vppService = vppService;
            _logger = logger;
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

        // ✅ Ajout de ces deux propriétés
        public bool AllBobinesCompleted { get; set; } = false;
        public string? StatusMessage { get; set; }


        public void OnGet() { }

        // 🔧 Méthode pour configurer le client HTTP avec les cookies d'authentification
        private HttpClient ConfigureHttpClientWithAuth()
        {
            var client = _clientFactory.CreateClient("WithCookies");
            client.BaseAddress ??= new Uri("https://localhost:7176");

            // 🍪 Copie des cookies d'authentification depuis la requête actuelle
            if (HttpContext.Request.Cookies.Count > 0)
            {
                var cookieHeader = string.Join("; ",
                    HttpContext.Request.Cookies.Select(c => $"{c.Key}={c.Value}"));

                client.DefaultRequestHeaders.Add("Cookie", cookieHeader);
            }

            return client;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            _logger.LogInformation("▶️ POST Scan déclenché pour RefProduit={RefProduit}, PartNumber={PartNumber}", RefProduit, PartNumber);

            if (string.IsNullOrWhiteSpace(RefProduit) || string.IsNullOrWhiteSpace(PartNumber))
            {
                _logger.LogWarning("❌ Référence produit ou Part Number manquant.");
                ModelState.AddModelError("", "❌ Référence produit ou Part Number manquant.");
                return Page();
            }

            var client = ConfigureHttpClientWithAuth();

            HttpResponseMessage response;
            try
            {
                _logger.LogInformation("📡 Appel API /api/vpp/valider/{RefProduit}", RefProduit);
                response = await client.PostAsJsonAsync($"/api/vpp/valider/{RefProduit}", new { partNumber = PartNumber });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "⛔ Erreur réseau lors de l'appel à l'API de validation VPP");
                ModelState.AddModelError("", $"⛔ Erreur réseau : {ex.Message}");
                return Page();
            }

            if (!response.IsSuccessStatusCode)
            {
                var erreur = await response.Content.ReadAsStringAsync();
                _logger.LogWarning("❌ API VPP renvoie erreur : {Erreur}", erreur);
                ModelState.AddModelError("", $"❌ Erreur de validation : {erreur}");
                return Page();
            }

            var resultat = await response.Content.ReadFromJsonAsync<PartNumberValidationResult>();
            if (resultat == null)
            {
                _logger.LogError("❌ Erreur : résultat de validation null.");
                ModelState.AddModelError("", "❌ Erreur lors de la récupération des données.");
                return Page();
            }

            _logger.LogInformation("✅ Bobine trouvée : {Description}, Test = {Test}", resultat.Description, resultat.Test);

            Description = resultat.Description;
            Test = resultat.Test;
            ShowPopup = true;
            return Page();
        }

   public async Task<IActionResult> OnPostAjouterValeurAsync()
{
    _logger.LogInformation("📝 Enregistrement Valeur + Commentaire pour RefProduit={RefProduit}, PartNumber={PartNumber}", RefProduit, PartNumber);

    var claim = User.FindFirst(ClaimTypes.NameIdentifier);
    if (claim == null || !int.TryParse(claim.Value, out int matricule))
    {
        _logger.LogWarning("❌ Utilisateur non identifié.");
        ModelState.AddModelError("", "❌ Utilisateur non identifié.");
        return Page();
    }

    if (string.IsNullOrWhiteSpace(RefProduit) || string.IsNullOrWhiteSpace(PartNumber))
    {
        _logger.LogWarning("❌ Données incomplètes.");
        ModelState.AddModelError("", "❌ Données incomplètes.");
        return Page();
    }

    string valeurFinale = Test.ToLower() == "ras" ? "" : Valeur?.Trim();
    _logger.LogDebug("🔧 Test = {Test} → Valeur envoyée : {Valeur}", Test, valeurFinale);

    var (success, msg) = await _vppService.AjouterValeurEtCommentaireAsync(RefProduit, PartNumber, valeurFinale, Commentaire, Test);

    if (!success)
    {
        _logger.LogWarning("❌ Échec Ajout VPP : {Msg}", msg);
        ModelState.AddModelError("", msg);
        return Page();
    }

    _logger.LogInformation("✅ Valeur et commentaire ajoutés avec succès. Vérification complétude...");

    var client = ConfigureHttpClientWithAuth();
    var response = await client.GetAsync($"/api/vpp/{RefProduit}/Complets");

    if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
    {
        _logger.LogWarning("⛔ Utilisateur non autorisé lors de la vérification de complétude.");
        return RedirectToPage("/Account/Login");
    }

    if (response.IsSuccessStatusCode)
    {
        var result = await response.Content.ReadFromJsonAsync<CompletCheckResponse>();
        if (result != null && result.complet)
        {
            _logger.LogInformation("✅ Toutes les bobines sont scannées → redirection vers Laser.");
            RedirectToLaser = true;
            return Page();
        }
        else
        {
            _logger.LogInformation("ℹ️ Bobines restantes à scanner.");
        }
    }
    else
    {
        _logger.LogWarning("❌ Erreur lors de la récupération de l'état de complétude.");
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
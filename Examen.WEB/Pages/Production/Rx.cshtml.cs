using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Net.Http.Json;

using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Interfaces.IProto; // Assure-toi que c’est le bon namespace de AddRxDto

namespace Examen.WEB.Pages.Production
{
    public class RxModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IRxService _rxService;
        public RxModel(IHttpClientFactory httpClientFactory, IRxService rxService)
        {
            _httpClientFactory = httpClientFactory;
            _rxService = rxService;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public AddRxDto Form { get; set; } = new(); // record class (pas positionnel)

        public string? Message { get; set; }
        public bool ShowModal { get; set; } = false;

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            if (!Form.Etat && (Form.Defauts == null || !Form.Defauts.Any()))
            {
                ModelState.AddModelError("", "❌ Au moins un défaut est requis si la carte est mauvaise.");
                return Page();
            }

            var success = await _rxService.AddRxAsync(Form, userMatricule, RefProduit);
            if (!success)
            {
                ModelState.AddModelError("", "❌ RX invalide.");
                return Page();
            }

            ShowModal = true;
            Message = "✅ RX enregistré avec succès.";
            return Page();
        }
    }
}
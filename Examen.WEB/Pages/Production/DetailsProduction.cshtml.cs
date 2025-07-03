using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Examen.WEB.Pages.GestionNpi
{
    public class DetailsProductionsModel : PageModel
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public DetailsProductionsModel(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        public ProcessDetailsResponse? ProcessDetails { get; set; }

        public async Task<IActionResult> OnGetAsync(string? refProduit)
        {
            RefProduit = refProduit ?? string.Empty;

            var client = _httpClientFactory.CreateClient();
            var url = $"https://localhost:7176/api/proto/etapes/process/details/{RefProduit}";

            try
            {
                ProcessDetails = await client.GetFromJsonAsync<ProcessDetailsResponse>(url);
            }
            catch
            {
                return NotFound("Erreur lors de la récupération des données.");
            }

            if (ProcessDetails == null)
            {
                return NotFound("Aucune donnée trouvée pour ce prototype.");
            }

            return Page();
        }
    }
}

using HiveQ.Core.Domain.Entite.ScoreCard;
using HiveQ.Core.Interfaces_Service.Serie.Cahier_de_Passasion;
using HiveQ.Core.InterfacesService.ScoreCard;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace HiveQ.Web.Pages.Serie.ScoreCard
{
    public class PpmParSemaineModel : PageModel
    {
        private readonly ISuiviHoraireService _service;

        public Dictionary<DateTime, List<CalculePpm>> PpmParSemaine { get; set; } = new();
        public Dictionary<DateTime, CalculePpmGlobal> PpmGlobalParSemaine { get; set; } = new();
        public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

        public bool IsAdminRole =>
            Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

        public bool IsOperatorRole =>
            Role == "CONTROLEUR" || Role == "TECHNICIENNE";

        public PpmParSemaineModel(ISuiviHoraireService service)
        {
            _service = service;
        }

        public async Task OnGetAsync()
        {
            // Appel à la méthode dans le service pour remplir les données
            (PpmParSemaine, PpmGlobalParSemaine) = await _service.RegrouperParSemaineAsync();
        }
    }
}

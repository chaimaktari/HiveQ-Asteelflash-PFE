using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Globalization;
using System.Security.Claims;

namespace Examen.WEB.Pages.Serie.ScoreCard
{
    public class TopDefautsModel : PageModel
    {
        private readonly ITopDefautsRepository _repo;

        public TopDefautsModel(ITopDefautsRepository repo)
        {
            _repo = repo;
        }

        public List<MoisTopDto> TopDefauts { get; set; } = new();
        public List<MoisTopDto> TopReferences { get; set; } = new();

        public List<string> MoisOrdonnes { get; set; } = new();
        public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

        public bool IsAdminRole =>
            Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

        public bool IsOperatorRole =>
            Role == "CONTROLEUR" || Role == "TECHNICIENNE";
        public async Task OnGetAsync()
        {
            var top = await _repo.GetAllAsync();

            var moisGroupes = top
                .GroupBy(t => t.Mois)
                .OrderBy(g => DateTime.ParseExact(g.Key, "MMMM", CultureInfo.CurrentCulture).Month)
                .ToList();

            MoisOrdonnes = moisGroupes.Select(g => g.Key).ToList();

            TopDefauts = moisGroupes.Select(g => new MoisTopDto
            {
                Mois = g.Key,
                TopNoms = new List<string>
            {
                g.First().Top1Defaut,
                g.First().Top2Defaut,
                g.First().Top3Defaut,
                g.First().Top4Defaut,
                g.First().Top5Defaut
            },
                TopQuantites = new List<int>
            {
                g.First().QuantiteTop1Defaut,
                g.First().QuantiteTop2Defaut,
                g.First().QuantiteTop3Defaut,
                g.First().QuantiteTop4Defaut,
                g.First().QuantiteTop5Defaut
            },
                AutresNom = "Autres",
                AutresQuantite = g.First().QuantiteTop5Defaut // à adapter si tu veux calculer "autres"
            }).ToList();

            TopReferences = moisGroupes.Select(g => new MoisTopDto
            {
                Mois = g.Key,
                TopNoms = new List<string>
            {
                g.First().Top1Reference,
                g.First().Top2Reference,
                g.First().Top3Reference,
                g.First().Top4Reference,
                g.First().Top5Reference
            },
                TopQuantites = new List<int>
            {
                g.First().QuantiteTop1Reference,
                g.First().QuantiteTop2Reference,
                g.First().QuantiteTop3Reference,
                g.First().QuantiteTop4Reference,
                g.First().QuantiteTop5Reference
            },
                AutresNom = "Autres",
                AutresQuantite = g.First().QuantiteTop5Reference // idem à adapter
            }).ToList();
        }
    }

    public class MoisTopDto
    {
        public string Mois { get; set; } = "";
        public List<string> TopNoms { get; set; } = new();
        public List<int> TopQuantites { get; set; } = new();
        public string AutresNom { get; set; } = "";
        public int AutresQuantite { get; set; }
    }

}

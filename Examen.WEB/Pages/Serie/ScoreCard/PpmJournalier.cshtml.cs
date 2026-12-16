using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Asteel.ApplicationCore.IRepository.IScoreCardRepo;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
public class PpmJournalierModel : PageModel
{
    private readonly IServiceCalculePpm _ppmService;
    private readonly ICalculePpmGlobalRepository _ppmGlobalRepo;

    public PpmJournalierModel(
        IServiceCalculePpm ppmService,
        ICalculePpmGlobalRepository ppmGlobalRepo) 
    {
        _ppmService = ppmService;
        _ppmGlobalRepo = ppmGlobalRepo;
    }

    public Dictionary<DateTime, List<CalculePpm>> PpmParDate { get; set; } = new();
    public Dictionary<DateTime, CalculePpmGlobal?> PpmGlobalParDate { get; set; } = new();
    
    public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

    public bool IsAdminRole =>
        Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

    public bool IsOperatorRole =>
        Role == "CONTROLEUR" || Role == "TECHNICIENNE";

    public async Task OnGetAsync()
    {
        PpmParDate = new();
        PpmGlobalParDate = new();

        bool aDesDonnees = false;

        // Cherche les 7 derniers jours
        for (int i = 0; i < 7; i++)
        {
            var date = DateTime.Today.AddDays(-i);
            var dateDebut = date.Date.AddHours(6);
            var dateFin = dateDebut.AddHours(24);

            var lignes = await _ppmService.GetAllByDateAsync(dateDebut, dateFin, "Journalier");

            if (lignes != null && lignes.Any())
            {
                aDesDonnees = true;
                PpmParDate[date.Date] = lignes;

                var ppmGlobal = await _ppmGlobalRepo.GetAsync(dateDebut, "Journalier");
                PpmGlobalParDate[date.Date] = ppmGlobal;
            }
        }

        // Si aucune donnée sur les 7 derniers jours, cherche sur les 30 derniers jours jusqu'à trouver la première date disponible
        if (!aDesDonnees)
        {
            for (int i = 7; i < 30; i++)
            {
                var date = DateTime.Today.AddDays(-i);
                var dateDebut = date.Date.AddHours(6);
                var dateFin = dateDebut.AddHours(24);

                var lignes = await _ppmService.GetAllByDateAsync(dateDebut, dateFin, "Journalier");

                if (lignes != null && lignes.Any())
                {
                    PpmParDate[date.Date] = lignes;

                    var ppmGlobal = await _ppmGlobalRepo.GetAsync(dateDebut, "Journalier");
                    PpmGlobalParDate[date.Date] = ppmGlobal;

                    break; 
                }
            }
        }
    
}
}

using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using System.Security.Claims;

public class RebutAnnuelModel : PageModel
{
    private readonly IRebutAnnuelService _service;

    public RebutAnnuelModel(IRebutAnnuelService service)
    {
        _service = service;
    }

    [BindProperty]
    public decimal ValeurRebutEuros { get; set; }

    [BindProperty]
    public decimal ValeurCaEuros { get; set; }
    public int MoisActuel { get; set; } = DateTime.Now.Month;
    public int Annee { get; set; } = DateTime.Now.Year;

    public decimal? TauxRebutPourcent { get; set; }
   
    public int Mois { get; set; }
    public int Semaine { get; set; }

    public string? Message { get; set; }

    public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

    public bool IsAdminRole =>
        Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

    public bool IsOperatorRole =>
        Role == "CONTROLEUR" || Role == "TECHNICIENNE";

    public async Task<IActionResult> OnPostAsync()
    {
        InitialiserDate();

        if (ValeurCaEuros <= 0)
        {
            ModelState.AddModelError(string.Empty, "❌ La valeur CA doit être strictement supérieure à 0.");
            return Page();
        }

        TauxRebutPourcent = Math.Round((ValeurRebutEuros / ValeurCaEuros) * 100, 2);

        var rebut = new RebutAnnuel
        {
            Annee = Annee,
            Mois = Mois,
            Semaine = Semaine,
            ValeurRebutEuros = ValeurRebutEuros,
            ValeurCaEuros = ValeurCaEuros,
            TauxRebutPourcent = TauxRebutPourcent.Value
        };

        await _service.AjouterOuMettreAJourAsync(rebut);

        Message = "✅ Rebut enregistré avec succès.";
        return RedirectToPage(); // Recharge la page après ajout
    }
    public List<RebutAnnuel> Historique { get; set; } = new();
public int SemaineActuelle { get; set; }

public async Task OnGetAsync()
{
    InitialiserDate();
    Historique = (await _service.RecupererToutAsync())
        .OrderBy(r => r.Semaine)
        .ToList();

    var now = DateTime.Now;
    var cal = CultureInfo.CurrentCulture.Calendar;
    SemaineActuelle = cal.GetWeekOfYear(now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);
}

    private void InitialiserDate()
    {
        var now = DateTime.Now;
        var cal = CultureInfo.CurrentCulture.Calendar;

        // ✅ 1. Calcul de la semaine ISO
        Semaine = cal.GetWeekOfYear(now, CalendarWeekRule.FirstFourDayWeek, DayOfWeek.Monday);

        // ✅ 2. Trouver le lundi de la semaine ISO
        int delta = DayOfWeek.Monday - now.DayOfWeek;
        if (delta > 0) delta -= 7;
        var lundiSemaine = now.AddDays(delta);

        // ✅ 3. Affecter Mois et Annee à partir de ce lundi
        Mois = lundiSemaine.Month;
        Annee = lundiSemaine.Year;
    }


}

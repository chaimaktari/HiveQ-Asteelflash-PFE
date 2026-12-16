using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

public class PpmParMoisModel : PageModel
{
    private readonly ISuiviHoraireService _service;

    public PpmParMoisModel(ISuiviHoraireService service)
    {
        _service = service;
    }

    public Dictionary<DateTime, List<CalculePpm>> PpmParMois { get; set; } = new();
    public Dictionary<DateTime, CalculePpmGlobal> PpmGlobalParMois { get; set; } = new();
    public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

    public bool IsAdminRole =>
        Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

    public bool IsOperatorRole =>
        Role == "CONTROLEUR" || Role == "TECHNICIENNE";

    public async Task OnGetAsync()
    {
        PpmParMois = await _service.RegrouperParMoisAsync();
        PpmGlobalParMois = await _service.RegrouperGlobalParMoisAsync();
    }
}

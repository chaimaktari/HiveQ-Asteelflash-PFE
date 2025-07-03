using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace Examen.WEB.Pages.Serie.SuiviProduction
{
    public class SuiviModel : PageModel
    {
        
        private readonly ISuiviHoraireService _service;

        public List<RecordSuiviHoraire> Cycles { get; set; } = new();

        public SuiviModel(ISuiviHoraireService service)
        {
            _service = service;
        }

        public async Task OnGetAsync()
        {
            Cycles = await _service.RegrouperParCycle1hAsync();
        }
    }
}
    
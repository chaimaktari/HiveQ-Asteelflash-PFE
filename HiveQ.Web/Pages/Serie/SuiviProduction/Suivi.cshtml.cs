using HiveQ.Core.Interfaces_Service.Serie.Cahier_de_Passasion;
using HiveQ.Core.Record.Serie.Cahier_de_passasion;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace HiveQ.Web.Pages.Serie.SuiviProduction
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
    
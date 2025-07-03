using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Examen.WEB.Pages.Serie
{
    public class HistoriqueModel : PageModel
    {
        private readonly ISuiviParReferenceService _service;


        public HistoriqueModel(ISuiviParReferenceService service)
        {
            _service = service;
        }

        public List<SuiviReferenceWithUserDto> References { get; set; } = new();

        public async Task<IActionResult> OnGetDataAsync()
{
    var data = await _service.GetAllRefAsync();
    return new JsonResult(data);
}



      


    }
}

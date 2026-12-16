using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static Examen.WEB.Pages.Production.KpiModel;

namespace Examen.WEB.Pages.Production
{
    public class KpiModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; }
        public void OnGet()
        {

        }
    }
}

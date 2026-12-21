using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using static HiveQ.Web.Pages.Production.KpiModel;

namespace HiveQ.Web.Pages.Production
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

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HiveQ.Web.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class ValidationCarteModel : PageModel
    {
        public string RefProduit { get; set; } = string.Empty;

        public void OnGet(string refProduit)
        {
            RefProduit = refProduit;
        }
    }
}

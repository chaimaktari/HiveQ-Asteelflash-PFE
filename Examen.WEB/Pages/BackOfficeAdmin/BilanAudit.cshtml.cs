using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;

namespace Examen.WEB.Pages.ScoreCard
{
    public class BilanAuditModel : PageModel
    {

        public string Role => User?.FindFirst(ClaimTypes.Role)?.Value ?? "";

        public bool IsAdminRole =>
            Role == "ADMIN" || Role == "ING_QUALITE" || Role == "ING_PROCESS";

        public bool IsOperatorRole =>
            Role == "CONTROLEUR" || Role == "TECHNICIENNE";

        public void OnGet() { }
    }

}
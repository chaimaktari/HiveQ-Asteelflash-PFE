using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

namespace Examen.WEB.Pages.Production
{
    public class RedirigerModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public RedirigerModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        public async Task<IActionResult> OnGetAsync(string refProduit)
        {
            var client = _clientFactory.CreateClient("WithCookies");

            // Vérifie VPP
            var vppRes = await client.GetAsync($"/api/vpp/{refProduit}/complet");
            var vppData = await vppRes.Content.ReadFromJsonAsync<EtapeResponse>();

            if (vppData == null || !vppData.complet)
                return RedirectToPage("/Production/Vpp", new { refProduit });

            // Vérifie Laser
            var laserRes = await client.GetAsync($"/api/laser/{refProduit}/complet");
            var laserData = await laserRes.Content.ReadFromJsonAsync<EtapeResponse>();

            if (laserData == null || !laserData.complet)
                return RedirectToPage("/Production/Laser", new { refProduit });

            // Sinon on va vers DEK
            return RedirectToPage("/Production/Dek", new { refProduit });
        }

        public class EtapeResponse
        {
            public bool success { get; set; }
            public bool complet { get; set; }
        }
    }
}

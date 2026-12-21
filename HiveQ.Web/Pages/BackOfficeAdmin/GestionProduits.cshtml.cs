using HiveQ.Core.Domain.Entite.serie.Cahier_de_passasion;
using HiveQ.Core.InterfacesService.ISerie.ICahier_de_Passasion;
using HiveQ.Core.Services.ProtoService;
using HiveQ.Core.Domain.Entite;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace HiveQ.Web.Pages.BackOfficeAdmin
{
    public class GestionProduitsModel : PageModel
    {
        private readonly IGestionProduitsService _produitsService;

        public GestionProduitsModel(IGestionProduitsService produitsService)
        {
            _produitsService = produitsService;
        }

        [BindProperty(SupportsGet = true)]
        public string ReferanceCartes { get; set; } = string.Empty;

        public List<GestionProduits> Produits { get; set; } = new();
        public List<string> CartesExistantes { get; set; } = new();

        public async Task OnGetAsync()
        {
            var produits = await _produitsService.GetAllAsync();
            Produits = produits.ToList();
            CartesExistantes = produits.Select(p => p.ReferanceCartes).Distinct().ToList();
        }
    }

}

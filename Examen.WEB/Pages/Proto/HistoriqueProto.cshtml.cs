using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using Asteel.ApplicationCore.Interfaces.IProto;
using ProtoEntity = Asteel.ApplicationCore.Domain.Entite.Proto;


namespace Examen.WEB.Pages.Proto
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class HistoriqueProtoModel : PageModel
    {
        private readonly IProtoService _protoService;

        public HistoriqueProtoModel(IProtoService protoService)
        {
            _protoService = protoService;
        }

        public List<ProtoEntity> Protos { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchTerm { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SelectedStatut { get; set; }

        public void OnGet()
        {
            var liste = _protoService.ObtenirTousLesProtos();

            if (!string.IsNullOrWhiteSpace(SearchTerm))
            {
                SearchTerm = SearchTerm.Trim().ToLower();
                liste = liste.Where(p =>
                    (!string.IsNullOrEmpty(p.RefProduit) && p.RefProduit.ToLower().Contains(SearchTerm)) ||
                    (!string.IsNullOrEmpty(p.Client) && p.Client.ToLower().Contains(SearchTerm)) ||
                    (!string.IsNullOrEmpty(p.LigneProduction) && p.LigneProduction.ToLower().Contains(SearchTerm))
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(SelectedStatut))
            {
                liste = liste.Where(p => p.Statut?.ToLower() == SelectedStatut.ToLower()).ToList();
            }

            Protos = liste.OrderByDescending(p => p.Date).ToList();
        }
    }
}

using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Domain.Entite;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Claims;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;

namespace Examen.WEB.Pages.Production
{
    [Authorize(Roles = "TECHNICIENNE")]
    public class AoiModel : PageModel
    {
        private readonly IAoiService _aoiService;
        private readonly IDefautAoiRepository _defautRepo;

        public AoiModel(IAoiService aoiService, IDefautAoiRepository defautRepo)
        {
            _aoiService = aoiService;
            _defautRepo = defautRepo;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public string CarteModel { get; set; } = string.Empty;

        [BindProperty]
        public bool Tracabilite { get; set; }

        [BindProperty]
        public bool ProgValide { get; set; }

        [BindProperty]
        public bool AjouterDefaut { get; set; }

        [BindProperty]
        public List<DefautAoi> DefautsAffectes { get; set; } = new(); // Cochés ou non

        [BindProperty]
        public List<DefautAoi> DefautsAjoutes { get; set; } = new(); // Ajoutés via bouton

        public string? Message { get; set; }

        public async Task OnGetAsync(string refProduit)
        {
            RefProduit = refProduit;
            CarteModel = refProduit;


            // Charger les défauts affectés par l’ingénieur
            var existants = await _defautRepo.GetByRefProduitAsync(refProduit); // à implémenter dans le repo
            DefautsAffectes = existants ?? new List<DefautAoi>();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                ModelState.AddModelError("", "❌ Utilisateur non identifié.");
                return Page();
            }

            // Fusionner les deux listes
            var defautsFinal = new List<DefautAoi>();

            // 🟩 Défauts affectés par l’ingénieur — coché = détecté
            foreach (var def in DefautsAffectes)
            {
                defautsFinal.Add(new DefautAoi
                {
                    Repere_Topo = def.Repere_Topo,
                    Defaut = def.Defaut,
                    Position = def.Position ?? "",
                    EstDetecte = def.EstDetecte
                });
            }

            // 🟦 Défauts ajoutés manuellement
            if (AjouterDefaut)
            {
                foreach (var def in DefautsAjoutes)
                {
                    defautsFinal.Add(new DefautAoi
                    {
                        Repere_Topo = def.Repere_Topo,
                        Defaut = def.Defaut,
                        Position = def.Position ?? "",
                        EstDetecte = true
                    });
                }
            }

            
            var dto = new AddAoiDto(
    Carte_model: CarteModel,
    Tracabilite: Tracabilite,
    Prog_valide: ProgValide,
    Defaut: AjouterDefaut,
    Defauts: defautsFinal
);

            var success = await _aoiService.AjouterAoi(dto, RefProduit, matricule);



            if (!success)
            {
                ModelState.AddModelError("", "❌ Échec de l'ajout AOI.");
                return Page();
            }

            Message = "✅ AOI ajouté avec succès.";
            return Page();
        }
    }
}

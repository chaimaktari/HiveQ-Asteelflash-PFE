using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.InterfacesService.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;

namespace Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion
{
    public class GestionProduitsService : IGestionProduitsService
    {
        private readonly IGestionProduitsRepository _repo;

        public GestionProduitsService(IGestionProduitsRepository repo)
        {
            _repo = repo;
        }
        public async Task AjouterPlusieursProduitsAsync(List<AddMultipleReferencesDto> produits)
        {
            foreach (var produitDto in produits)
            {
                var produit = new GestionProduits
                {
                    ReferanceCartes = produitDto.ReferanceCartes,
                    ReferencesAssociees = produitDto.References
                        .Select(r => new ReferenceAssociee
                        {
                            Ref = r.Ref,
                            PartNumber = r.PartNumber
                        }).ToList()
                };
                await _repo.AjouterAsync(produit);
            }
        }

        public async Task AjouterAvecReferencesAsync(AddProduitDto dto)
        {
            var produit = new GestionProduits
            {
                ReferanceCartes = dto.ReferanceCartes,
                ReferencesAssociees = dto.References.Select(r => new ReferenceAssociee
                {
                    Ref = r.Ref,
                    PartNumber = r.PartNumber
                }).ToList()
            };

            await _repo.AjouterAsync(produit);
        }

          public async Task<IEnumerable<GestionProduits>> GetAllAsync() => await _repo.GetAllAsync();

        public async Task<List<GestionProduitsDto>> GetAllAvecReferencesAsync()
        {
            var produits = await _repo.GetAllAsync();

            return produits.Select(p => new GestionProduitsDto
            {
                ReferanceCartes = p.ReferanceCartes,
                References = p.ReferencesAssociees.Select(r => new ReferenceDto
                {
                    Ref = r.Ref,
                    PartNumber = r.PartNumber
                }).ToList()
            }).ToList();
        }


        public async Task<GestionProduits?> GetByIdAsync(int id) => await _repo.GetByIdAsync(id);

        public async Task SupprimerAsync(int id) => await _repo.SupprimerAsync(id);

        public async Task MettreAJourAsync(int id, AddProduitDto dto)
        {
            var produit = await _repo.GetByIdAsync(id);
            if (produit == null) return;

            produit.ReferanceCartes = dto.ReferanceCartes;
            produit.ReferencesAssociees = dto.References.Select(r => new ReferenceAssociee
            {
                Ref = r.Ref,
                PartNumber = r.PartNumber
            }).ToList();

            await _repo.MettreAJourAsync(produit);
        }

        public async Task<IEnumerable<ReferenceDto>> GetReferencesByReferanceCartesAsync(string referanceCartes)
        {
            var produit = await _repo.GetByReferanceCartesAsync(referanceCartes);
            if (produit is null || produit.ReferencesAssociees is null)
                return Enumerable.Empty<ReferenceDto>();

            return produit.ReferencesAssociees.Select(r => new ReferenceDto
            {
                Ref = r.Ref,
                PartNumber = r.PartNumber
            });
        }

        public async Task AjouterReferencesAsync(string referanceCartes, List<ReferenceDto> dtos)
        {
            var produit = await _repo.GetByReferanceCartesAsync(referanceCartes);
            if (produit == null)
                throw new InvalidOperationException("Produit introuvable");

            foreach (var dto in dtos)
            {
                produit.ReferencesAssociees.Add(new ReferenceAssociee
                {
                    Ref = dto.Ref,
                    PartNumber = dto.PartNumber,
                    GestionProduitsId = produit.Id 
                });
            }

            await _repo.MettreAJourAsync(produit);
        }

        public async Task<bool> SupprimerCarteAsync(string referanceCartes)
        {
            var produit = await _repo.GetByReferanceCartesAsync(referanceCartes);
            if (produit == null)
                return false;

            await _repo.SupprimerAsync(produit.Id);
            return true;
        }

        public async Task SupprimerReferenceAsync(string referanceCartes, string? refName, string? partNumber)
        {
            if (string.IsNullOrEmpty(refName) && string.IsNullOrEmpty(partNumber))
                throw new ArgumentException("❌ ref ou partNumber requis.");

            // 1. Charger la carte avec ses références
            var produit = await _repo.GetByReferanceCartesAsync(referanceCartes);
            if (produit == null)
                throw new InvalidOperationException($"❌ Carte '{referanceCartes}' introuvable.");

            // 2. Trouver la référence à supprimer
            var reference = produit.ReferencesAssociees.FirstOrDefault(r =>
                (!string.IsNullOrEmpty(refName) && r.Ref == refName) ||
                (!string.IsNullOrEmpty(partNumber) && r.PartNumber == partNumber));

            if (reference == null)
                throw new InvalidOperationException("❌ Référence non trouvée.");

            // 3. Supprimer de la liste (ne pas toucher au context directement)
            produit.ReferencesAssociees.Remove(reference);

            // 4. Mise à jour via le repository
            await _repo.MettreAJourAsync(produit);
        }

    }


}

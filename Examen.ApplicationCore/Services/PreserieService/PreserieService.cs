using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IPserie;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.IRepository.IPreserieRepo;
using Asteel.ApplicationCore.Record.Preserie;
using Asteel.ApplicationCore.Record.Presserie;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;


namespace Asteel.ApplicationCore.Services.preseries
{

    public class PreserieService : IPreserieService
    {
        private readonly IPreserieRepository _preserieRepo;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public PreserieService(IPreserieRepository preserieRepo, IHttpContextAccessor httpContextAccessor)
        {
            _preserieRepo = preserieRepo;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task AjouterAsync(PreserieDto dto)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var claim = httpContext?.User.FindFirst(ClaimTypes.NameIdentifier);

            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                throw new Exception("❌ Utilisateur non authentifié.");

            var entity = new Preserie
            {
                RefProduit = dto.RefProduit,
                Client = dto.Client,
                PCB = dto.PCB,
                LigneProduction = dto.LigneProduction,
                LigneProductionCms = dto.LigneProductionCms,
                DateMigration = DateTime.Now,
                UserMatricule = userMatricule
            };

            await _preserieRepo.AjouterAsync(entity);
        }

        public async Task UpdatePreserieAsync(string refProduit, PreserieDto dto)
        {
            var entity = await _preserieRepo.GetByRefProduitAsync(refProduit.Trim());
            if (entity == null)
                throw new Exception("❌ Prototype présérie introuvable.");

            // Mise à jour des champs
            entity.Client = dto.Client;
            entity.PCB = dto.PCB;
            entity.LigneProduction = dto.LigneProduction;
            entity.LigneProductionCms = dto.LigneProductionCms;
            entity.DateMigration = DateTime.Now;

            await _preserieRepo.MettreAJourAsync(entity);
        }

        public async Task<List<Preserie>> GetAllAsync()
        {
            return await _preserieRepo.GetAllAsync();
        }

        public async Task<Preserie?> GetByRefProduitAsync(string refProduit)
        {
            return await _preserieRepo.GetByRefProduitAsync(refProduit.Trim());
        }

        public async Task SupprimerAsync(string refProduit)
        {
            var preserie = await _preserieRepo.GetByRefProduitAsync(refProduit.Trim());
            if (preserie == null)
                throw new Exception("❌ Référence inexistante.");
            await _preserieRepo.SupprimerAsync(preserie);
        }

        public async Task<bool> ExisteAsync(string refProduit)
        {
            var preserie = await _preserieRepo.GetByRefProduitAsync(refProduit.Trim());
            return preserie != null;
        }
    }
}

   

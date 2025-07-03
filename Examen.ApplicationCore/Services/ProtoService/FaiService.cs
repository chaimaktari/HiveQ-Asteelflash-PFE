using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class FaiService : IFaiService
    {
        private readonly IFaiRepository _faiRepo;

        public FaiService(IFaiRepository faiRepo)
        {
            _faiRepo = faiRepo;
        }

        public async Task<bool> AjouterFaiAsync(AddFaiDto dto, int userMatricule, string refProduit)
        {
            if (!dto.EtatCarte && (dto.Defauts == null || !dto.Defauts.Any()))
                return false; // ❌ Si la carte n'est pas OK, il faut des défauts

            var fai = new Fai
            {
                EtatCarte = dto.EtatCarte,
                RefProduit = refProduit,
                UserMatricule = userMatricule,
                DateFAI = DateTime.UtcNow,
                Defauts = dto.EtatCarte ? null : dto.Defauts // ✅ seulement si EtatCarte == false
            };

            await _faiRepo.AjouterFaiAsync(fai);
            return true;
        }

        public async Task<Fai?> GetByIdAsync(int id)
        {
            return await _faiRepo.GetByIdAsync(id);
        }

        public async Task<List<Fai>> GetAllAsync()
        {
            return await _faiRepo.GetAllAsync();
        }

        public async Task<bool> UpdateFaiAsync(Fai fai)
        {
            var existingFai = await _faiRepo.GetByIdAsync(fai.Id);
            if (existingFai == null)
                return false;

            existingFai.EtatCarte = fai.EtatCarte;
            existingFai.RefProduit = fai.RefProduit;
            existingFai.UserMatricule = fai.UserMatricule;
            existingFai.DateFAI = fai.DateFAI;

            await _faiRepo.UpdateFaiAsync(existingFai);
            return true;
        }

        public async Task<bool> DeleteFaiAsync(int id)
        {
            var fai = await _faiRepo.GetByIdAsync(id);
            if (fai == null)
                return false;

            await _faiRepo.DeleteFaiAsync(fai);
            return true;
        }

        public async Task<List<FaiFullResponse>> GetFaiFullByRefAsync(string refProduit)
        {
            return await _faiRepo.GetFaiFullByRefAsync(refProduit);
        }

        public async Task<(bool success, bool complet)> EstCompletFais(string refProduit)
        {
            try
            {
                var complet = await _faiRepo.EstCompletFais(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }
    }

}
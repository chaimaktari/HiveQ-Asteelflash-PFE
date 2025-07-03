using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.Services.ProtoService
{

    public class FourService : IFourService
    {
        private readonly IFourRepository _repo;

        public FourService(IFourRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Four>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Four?> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<bool> Add(AddFourDto dto, int userMatricule, string refProduit)
        {
            var four = new Four
            {
                Vitesse = dto.Vitesse,
                Nom_de_profil = dto.Nom_de_profil,
                Zone1 = dto.Zone1,
                Zone2 = dto.Zone2,
                Zone3 = dto.Zone3,
                Zone4 = dto.Zone4,
                Zone5 = dto.Zone5,
                Zone6 = dto.Zone6,
                Zone7 = dto.Zone7,
                Zone8 = dto.Zone8,
                Zone9 = dto.Zone9,
                Zone10 = dto.Zone10,
                UserMatricule = userMatricule,
                RefProduit = refProduit
            };

            await _repo.Add(four);
            await _repo.Save();
            return true;
        }

        public async Task<bool> Update(Four four)
        {
            var exist = await _repo.GetById(four.Id);
            if (exist == null) return false;

            exist.Vitesse = four.Vitesse;
            exist.Nom_de_profil = four.Nom_de_profil;
            exist.Zone1 = four.Zone1;
            exist.Zone2 = four.Zone2;
            exist.Zone3 = four.Zone3;
            exist.Zone4 = four.Zone4;
            exist.Zone5 = four.Zone5;
            exist.Zone6 = four.Zone6;
            exist.Zone7 = four.Zone7;
            exist.Zone8 = four.Zone8;
            exist.Zone9 = four.Zone9;
            exist.Zone10 = four.Zone10;
            exist.RefProduit = four.RefProduit;
            exist.UserMatricule = four.UserMatricule;

            await _repo.Update(exist);
            await _repo.Save();
            return true;
        }

        public async Task<bool> Delete(int id)
        {
            var exist = await _repo.GetById(id);
            if (exist == null) return false;

            await _repo.Delete(exist);
            await _repo.Save();
            return true;
        }

        public async Task<FourResponse?> GetFourAvecNomByRefAsync(string refProduit)
        {
            return await _repo.GetFourAvecNomByRefAsync(refProduit);
        }


        public async Task<(bool success, bool complet)> EstCompletAoi(string refProduit)
        {
            try
            {
                var complet = await _repo.EstCompletFour(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }

    }
}
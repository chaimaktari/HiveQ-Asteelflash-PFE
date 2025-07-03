using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;
using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;


namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class AoiService : IAoiService
    {
        private readonly IAoiRepository _repo;
        private readonly IDefautAoiRepository _defautRepo;
        private readonly IUserRepository _userRepository;
        private readonly IProtoRepository _protoRepo;
        public AoiService(IAoiRepository repo, IDefautAoiRepository defautRepo, IUserRepository userRepo , IProtoRepository protoRepo)
        {
            _repo = repo;
            _defautRepo = defautRepo;
            _userRepository = userRepo;
            _protoRepo = protoRepo;
           
        }

        public async Task<Aoi?> GetAoiById(int id)
            => await _repo.GetAoiById(id);

        public async Task<List<Aoi>> GetAllAoi() => await _repo.GetAllAoi();


        public async Task<bool> AjouterAoi(Aoi aoi, List<DefautAoi>? defauts)
        {
            await _repo.AjouterAoi(aoi);

            if (defauts != null && defauts.Any())
            {
                foreach (var def in defauts)
                    def.AoiId = aoi.Id;
                await _defautRepo.AjouterListeAsync(defauts);
            }

            return true;
        }


        //add aoi par tqp
        public async Task<bool> AjouterAoi(AddAoiDto dto, string refProduit, int userMatricule)
        {
            var utilisateur = await _userRepository.GetByMatriculeAsync(userMatricule);
            if (utilisateur == null) return false;

            // 🔍 Récupérer le prototype correspondant
            var proto = await _protoRepo.GetByRefProduitAsync(refProduit); // crée cette méthode si elle n'existe pas
            if (proto == null) return false;

            var aoi = new Aoi
            {
                Proto = proto,
                RefProduit = refProduit,
              // ProtoId = proto.Id, // ✅ Ajout de la clé étrangère correcte
                Carte_model = dto.Carte_model,
                Tracabilite = dto.Tracabilite,
                Prog_valide = dto.Prog_valide,
                UserMatricule = userMatricule,
                DateAoi = DateTime.Now,
                Defauts = new List<DefautAoi>()
            };

            if (dto.Defaut && dto.Defauts != null && dto.Defauts.Any())
            {
                foreach (var def in dto.Defauts)
                {
                    aoi.Defauts.Add(new DefautAoi
                    {
                        Repere_Topo = def.Repere_Topo,
                        Defaut = def.Defaut,
                        Position = def.Position,
                        EstDetecte = def.EstDetecte
                    });
                }
            }

            await _repo.AjouterAoi(aoi);
            return true;
        }



        public async Task<bool> UpdateAoi(Aoi aoi)
        {
            var exist = await _repo.GetAoiById(aoi.Id);
            if (exist == null) return false;

            exist.Carte_model = aoi.Carte_model;
            exist.Tracabilite = aoi.Tracabilite;
            exist.Prog_valide = aoi.Prog_valide;
            exist.RefProduit = aoi.RefProduit;
            exist.UserMatricule = aoi.UserMatricule;

            await _repo.UpdateAoi(exist);
            return true;
        }
        public async Task<bool> DeleteAoi(int id)
        {
            var exist = await _repo.GetAoiById(id);
            if (exist == null) return false;
            await _repo.DeleteAoi(exist);
            return true;
        }

        public async Task<List<AoiResponse>> GetAllAoiAvecNomByRefAsync(string refProduit)
        {
            return await _repo.GetAllAoiAvecNomByRefAsync(refProduit);
        }

        public async Task<(bool success, bool complet)> EstCompletAoi(string refProduit)
        {
            try
            {
                var complet = await _repo.EstCompletAoi(refProduit);
                return (true, complet);
            }
            catch
            {
                return (false, false);
            }
        }

        //pr ing
        public async Task<bool> AffecterDefautsModeleAsync(string refProduit, AffecterDefautDto dto, int userMatricule)
        {
            if (string.IsNullOrWhiteSpace(refProduit) || dto.Defauts == null || !dto.Defauts.Any())
                return false;

            var user = await _userRepository.GetByMatriculeAsync(userMatricule);
            if (user == null)
                return false;

            var proto = await _protoRepo.GetByRefProduitAsync(refProduit);
            if (proto == null)
                return false; // ❌ FK RefProduit non résolu → erreur garantie

            var aoi = new Aoi
            {
                RefProduit = refProduit,
                Carte_model = $"Carte_{refProduit}",
                Tracabilite = false,
                Prog_valide = false,
                DateAoi = DateTime.Now,
                UserMatricule = user.Matricule,
                User = user,
                Proto = proto, // ✅ obligatoire pour EF avec HasPrincipalKey
                Defauts = new List<DefautAoi>()
            };

            foreach (var def in dto.Defauts)
            {
                aoi.Defauts.Add(new DefautAoi
                {
                    Repere_Topo = def.Repere_Topo,
                    Defaut = def.Defaut,
                    Position = string.Empty,
                    EstDetecte = false
                });
            }

            await _repo.AjouterAoi(aoi);
            return true;
        }
    


}

}

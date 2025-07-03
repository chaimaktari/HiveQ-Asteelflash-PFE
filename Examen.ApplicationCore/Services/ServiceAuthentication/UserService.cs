using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Record.Presence;
using Asteel.ApplicationCore.Record.Proto.Response;
using Asteel.ApplicationCore.Repository;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;


namespace Asteel.ApplicationCore.Services.ServiceAuthentication
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepo;
        private readonly IProtoRepository _protoRepo; 

        public UserService(IUserRepository userRepo, IProtoRepository protoRepo)
        {
            _userRepo = userRepo;
            _protoRepo = protoRepo;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _userRepo.GetAllUsers(); // à créer dans ton UserRepository
        }

        public async Task<User?> GetByEmailAndMatriculeAsync(string email, int matricule)
        {
            return await _userRepo.GetUserByEmailAndMatriculeAsync(email, matricule);
        }

        public async Task<User?> FindByNomPrenomAsync(string nomPrenom)
        {
            return await _userRepo.FindByNomPrenomAsync(nomPrenom);
        }

        public async Task<List<User>> GetUsersByRoleAsync(string role)
        {
            return await _userRepo.GetUsersByRole(role);
        }
        public async Task<bool> UpdateUserAsync(int matricule, string nom, string prenom, string role)
        {
            var user = await _userRepo.GetByMatriculeAsync(matricule);
            if (user == null) return false;

            user.Nom = nom;
            user.Prenom = prenom;
            user.Role = role;

            await _userRepo.SaveChangesAsync();
            return true;
        }


        public async Task<List<UserResponsableDto>> GetIngenieursAsync()
        {
            var rolesIngenieur = new[] { "ING_QUALITE", "ING_PRODUCTION" }; // ajoute d'autres rôles si nécessaire

            var users = await _userRepo.GetIngenieursAsync();

            return users
                .Where(u => rolesIngenieur.Contains(u.Role))
                .Select(u => new UserResponsableDto
                {
                    Matricule = u.Matricule,
                    nom = $"{u.Nom} {u.Prenom}"
                })
                .ToList();
        }

        public async Task<List<User>> GetUtilisateursAffectesAsync(string refProduit)
        {
            return await _userRepo.GetUtilisateursAffectesAsync(refProduit);
        }

        public async Task<bool> AjouterListeAsync(List<AddAbsenceDto> absences)
        {
            foreach (var dto in absences)
            {
                // ✅ on cherche le proto par refProduit (si besoin)
                var proto = await _protoRepo.GetByRefProduitAsync(dto.RefProduit);
                if (proto == null) continue;

                var entity = new Absence
                {
                    UserMatricule = dto.UserMatricule,
                    RefProduit = dto.RefProduit,
                    // ProtoId = proto.Id, // si tu veux lier
                    EstPresent = dto.EstPresent,
                    Motif = dto.Motif ?? string.Empty,
                    Date = DateTime.UtcNow
                };

                await _userRepo.AjouterAsync(entity);
            }

            await _userRepo.SaveAsync(); // ✅ indispensable
            return true;
        }
    



}
    }

using Asteel.ApplicationCore.Record.Presence;
using Asteel.ApplicationCore.Record.Proto.Response;

using Examen.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Interfaces.IAuthentication
{
    public interface IUserService
    {
        Task<List<User>> GetAllUsersAsync();
        Task<User?> GetByEmailAndMatriculeAsync(string email, int matricule);
        Task<User?> FindByNomPrenomAsync(string nomPrenom);
        Task<List<User>> GetUsersByRoleAsync(string role);
        Task<bool> UpdateUserAsync(int matricule, string nom, string prenom, string role);
        Task<List<UserResponsableDto>> GetIngenieursAsync();
        Task<List<User>> GetUtilisateursAffectesAsync(string refProduit);
        Task<bool> AjouterListeAsync(List<AddAbsenceDto> absences);
        Task<bool> RefuserAffectationAsync(string refProduit, int matricule);
        Task<bool> AccepterAffectationAsync(int matricule, string refProduit);
        Task<string?> GetNomByMatriculeAsync(int matricule);
       
    }

}
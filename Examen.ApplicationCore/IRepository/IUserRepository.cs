using Asteel.ApplicationCore.Domain.Entite;
using Examen.ApplicationCore.Domain.Entite;
using Microsoft.EntityFrameworkCore;
namespace Asteel.ApplicationCore.Repository
{
    public interface IUserRepository
    {
       Task<User?> GetByMatriculeAsync(int matricule);
       Task AddAsync(User user);
       Task<bool> ExistsByMatriculeAsync(int matricule);
       Task UpdateAsync(User user);
       Task<User?> GetByRefreshTokenAsync(string refreshToken);
       Task DeleteAsync(User user);     
        Task<User?> FindByEmail(string email);
        Task UpdateUser(User user);
        Task SaveChangesAsync();
        Task<User?> GetUserByEmailAndMatriculeAsync(string email, int matricule);
        Task<User?> FindByToken(string token);
        Task<List<User>> GetUsersByMatriculesAsync(List<int> matricules);
        Task<User?> FindByNomPrenomAsync(string nomPrenom);
        Task<List<User>> GetUsersByRole(string role);
        Task<List<User>> GetAllUsers();
        Task<List<User>> GetIngenieursAsync();

        Task<List<User>> GetUtilisateursAffectesAsync(string refProduit);
        Task AjouterAsync(Absence absence);
        Task SaveAsync();

        Task<Absence?> GetAbsenceAsync(string refProduit, int matricule);
        Task MettreAJourAbsenceAsync(Absence absence);
        Task<List<Absence>> GetAbsencesParUserAsync(int matriculeUser);
        Task<string?> GetNomByMatriculeAsync(int matricule);

        Task<List<Absence>> GetAbsencesByRefProduitAndMatriculesAsync(string refProduit, List<int> matricules);

        //pr nom externe 
        Task<List<string>> GetNomsExternesParRefProduitAsync(string refProduit);



    }
}
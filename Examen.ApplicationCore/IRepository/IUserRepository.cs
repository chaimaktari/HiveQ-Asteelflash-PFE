using Asteel.ApplicationCore.Domain.Entite;
using Examen.ApplicationCore.Domain.Entite;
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
       
    }
}
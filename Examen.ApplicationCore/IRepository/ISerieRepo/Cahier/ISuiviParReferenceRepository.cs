using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Record.Serie.historique;
namespace Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier
{
    public interface ISuiviParReferenceRepository
    {
        Task<SuiviParReference?> GetByIdAsync(int id);
        Task<SuiviParReference?> GetByReferanceCartesAsync(string referanceCartes);
        //pr admin
        Task<List<SuiviParReference>> GetAllAsync();
        Task<List<SuiviParReference>> ObtenirTousPourUtilisateurAsync(int Matricule);
        Task AddAsync(SuiviParReference suivi);
        Task UpdateAsync(SuiviParReference suivi);
        Task DeleteAsync(int id);
        //pr historique 
        Task<List<SuiviReferenceWithUserDto>> GetAllByReferenceWithUserNamesAsync(string reference);
        Task<List<SuiviReferenceWithUserDto>> GetAllRefAsync();
    }
      

}

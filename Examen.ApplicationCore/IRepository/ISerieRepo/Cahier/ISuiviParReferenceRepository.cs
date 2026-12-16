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
        //pr ajout du mm ref au ligne dif au mm heur 
        Task<SuiviParReference?> GetByRefAndLigneAsync(string refCarte, string ligne);
        Task<bool> ExisteDoublonDansLigneAsync(string refCarte, string ligne, TimeSpan heureDebut, TimeSpan heureFin, int idIgnore);
        Task SupprimerParIdsAsync(List<int> ids);
        //pr historique 
        Task<List<SuiviReferenceWithUserDto>> GetAllByReferenceWithUserNamesAsync(string reference);
        Task<List<SuiviReferenceWithUserDto>> GetAllRefAsync();

        //pr calcul ppm
        Task<List<SuiviParReference>> GetByLigneAndDateAsync(string ligne, DateTime dateDebut, DateTime dateFin);

        Task<List<SuiviParReference>> GetByDateRangeAsync(DateTime dateDebut, DateTime dateFin);



    }


}

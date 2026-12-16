using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;

namespace Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier
{
    public interface ISuiviHoraireRepository
    {
        Task<SuiviHoraire?> GetByIdAsync(int id);
        Task<List<SuiviHoraire>> GetByRefProduitAsync(int suiviParReferenceId);
        Task DeleteRangeAsync(IEnumerable<int> ids);
        Task<int> CountAsync(IEnumerable<int> ids);
        Task AddRangeAsync(IEnumerable<SuiviHoraire> suivis);
        Task<List<int>> GetExistingReferenceIdsAsync();
        Task AddAsync(SuiviHoraire suivi);
        Task UpdateAsync(SuiviHoraire suivi);
        Task DeleteAsync(int id);
        //pr methode 1
        Task<List<SuiviHoraire>> GetAllWithReferencesAsync();
        Task EnregistrerCyclesAsync(List<RecordSuiviHoraire> cycles);
        //histo
        Task<List<SuiviHoraireWithUserDto>> GetAllHorairesAsync();

    }
}

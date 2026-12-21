using HiveQ.Core.Domain.Entite.serie.Cahier_de_passasion;
using HiveQ.Core.Record.Serie.Cahier_de_passasion;

namespace HiveQ.Core.IRepository.ISerieRepo.Cahier
{
    public interface IDefautDetecteSerieRepository
    {
        Task AddRangeAsync(List<DefautDetecteSerie> defauts);
        Task AddAsync(DefautDetecteSerie defaut);
        Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string referanceCartes);

        Task<DefautDetecteSerie?> GetByIdAsync(int id);
        Task UpdateAsync(DefautDetecteSerie defaut);
        Task DeleteAsync(DefautDetecteSerie defaut);

        Task<List<DefautDetecteSerie>> GetAllDefautsAsync();

        Task<List<DefautDetecteSerie>> GetDefautsParReferenceCarteAsync(string referenceCarte);
        Task<List<TopDefautsParMoisDto>> GetTop5DefautsEtReferencesParMoisAsync();
    }

}

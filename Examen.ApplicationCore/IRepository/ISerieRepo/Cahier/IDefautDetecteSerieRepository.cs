using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;


namespace Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier
{
    public interface IDefautDetecteSerieRepository
    {
        Task AddRangeAsync(List<DefautDetecteSerie> defauts);
        Task AddAsync(DefautDetecteSerie defaut);
        Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string referanceCartes);
  
    }

}

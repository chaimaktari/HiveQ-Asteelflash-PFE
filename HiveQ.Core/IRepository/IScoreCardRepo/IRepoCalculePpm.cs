using HiveQ.Core.Domain.Entite.ScoreCard;
using Microsoft.EntityFrameworkCore;


namespace HiveQ.Core.IRepository.IScoreCardRepo
{
    public interface IRepoCalculePpm
    {
        Task<List<CalculePpm>> GetAllAsync();
        Task DeleteManyAsync(List<int> ids);

        Task AjouterAsync(CalculePpm ppm);
        Task<bool> ExisteAsync(string ligne, DateTime dateDebut, string frequence);
        Task<IEnumerable<CalculePpm>> GetByFrequenceAsync(string frequence);
        //hethi nrmlt c bn 
        Task<CalculePpm?> GetTotalLigneAsync(string frequence);
        Task<CalculePpm?> GetAsync(string ligne, DateTime dateDebut, DateTime dateFin, string frequence);
        Task UpdateAsync(CalculePpm ppm);
        Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin);
        Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence);
        Task<CalculePpm?> SupprimerEtRetournerAsync(int id);

        Task<CalculePpm?> GetByIdAsync(int id);
        Task<List<CalculePpm>> GetByRefProduitAsync(int suiviParRefId);

        Task<CalculePpm?> GetAasync(string ligne, DateTime dateDebut, string frequence);


        Task AddRangeAsync(List<CalculePpm> ppms);
        Task UpdateRangeAsync(List<CalculePpm> ppms);

        //globale pr semaine
        Task<List<CalculePpm>> GetAllByFrequenceAndDateRangeAsync(string frequence, DateTime dateDebut, DateTime dateFin);

        //globale par semaine
        Task SupprimerParPeriodeEtFrequenceAsync(DateTime debut, DateTime fin, string frequence);


    }
}

using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Microsoft.EntityFrameworkCore;


namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface ICalculePpmGlobalRepository
    {

        Task<CalculePpmGlobal?> GetAsync(DateTime dateDebut, string frequence);
        Task AjouterAsync(CalculePpmGlobal ppmGlobal);
        Task UpdateAsync(CalculePpmGlobal ppmGlobal);
        Task SupprimerAsync(int id);
        Task<List<CalculePpmGlobal>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence);
        Task<List<CalculePpmGlobal>> GetAllAsync();
        Task<List<CalculePpmGlobal>> GetByFrequenceAsync(string frequence);
        //pr dashbord
       Task<CalculePpmGlobal?> GetDernierJournalierAsync();
       


    }
}

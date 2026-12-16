using Asteel.ApplicationCore.Domain.Entite.ScoreCard;

namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface ITopDefautsRepository
    {
        Task<List<TopDefauts>> GetAllAsync();
        Task<TopDefauts?> GetByIdAsync(int id);
        Task AjouterAsync(TopDefauts topDefaut);
        Task MettreAJourAsync(TopDefauts topDefaut);
        Task SupprimerAsync(int id);
        Task<TopDefauts?> GetByAnneeEtMoisAsync(int annee, string mois);

    }

}

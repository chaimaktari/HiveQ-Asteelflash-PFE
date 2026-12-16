using Asteel.ApplicationCore.Domain.Entite.ScoreCard;

namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface IRebutAnnuelRepository
    {
        Task<List<RebutAnnuel>> GetAllAsync();
        Task<RebutAnnuel?> GetByMoisAnneeAsync(int mois, int annee);
        Task AjouterOuMettreAJourAsync(RebutAnnuel rebut);
        Task SupprimerAsync(int id);
        Task SupprimerParAnneeAsync(int annee);
        Task<RebutAnnuel?> GetByAnneeMoisSemaineAsync(int annee, int mois, int semaine);

    }

}

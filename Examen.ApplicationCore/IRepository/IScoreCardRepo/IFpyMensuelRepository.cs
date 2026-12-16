using Asteel.ApplicationCore.Domain.Entite.ScoreCard;


namespace Asteel.ApplicationCore.IRepository.IScoreCardRepo
{
    public interface IFpyMensuelRepository
    {
        Task<List<FpyMensuel>> GetAllAsync();
        Task<FpyMensuel?> GetByLigneAndMoisAsync(string ligne, int mois, int annee);
        Task AddOrUpdateAsync(FpyMensuel fpy);
        Task SupprimerParPeriodeAsync(int mois, int annee);

    }

}

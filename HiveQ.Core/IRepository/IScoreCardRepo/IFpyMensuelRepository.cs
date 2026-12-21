using HiveQ.Core.Domain.Entite.ScoreCard;


namespace HiveQ.Core.IRepository.IScoreCardRepo
{
    public interface IFpyMensuelRepository
    {
        Task<List<FpyMensuel>> GetAllAsync();
        Task<FpyMensuel?> GetByLigneAndMoisAsync(string ligne, int mois, int annee);
        Task AddOrUpdateAsync(FpyMensuel fpy);
        Task SupprimerParPeriodeAsync(int mois, int annee);

    }

}

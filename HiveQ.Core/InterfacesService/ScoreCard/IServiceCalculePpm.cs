using HiveQ.Core.Domain.Entite.ScoreCard;


namespace HiveQ.Core.InterfacesService.ScoreCard
{
    public interface IServiceCalculePpm
    {
        Task<IEnumerable<CalculePpm>> GetPpmByFrequenceAsync(string frequence);
        //hethi shiha 
        Task<CalculePpm?> GetTotalLigneAsync(string frequence);
        Task DeleteCalculPpmsAsync(List<int> ids);
        // Task SupprimerEtRecalculerCalculePpmAsync(int id);

        Task<List<CalculePpm>> GetAllByDateAsync(DateTime dateDebut, DateTime dateFin, string frequence);


    }
}

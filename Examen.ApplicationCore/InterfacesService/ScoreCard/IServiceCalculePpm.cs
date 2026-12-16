using Asteel.ApplicationCore.Domain.Entite.ScoreCard;


namespace Asteel.ApplicationCore.InterfacesService.ScoreCard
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

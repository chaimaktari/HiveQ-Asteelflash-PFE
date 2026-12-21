using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;


namespace HiveQ.Core.IRepository
{
    public interface ISpiRepository
    {
        Task AjouterSpi(SPI spi);
        Task SaveSpi();
        Task<List<SPI>> GetAllSpiByRefProduit(string refProduit);
        Task<bool> EstCompletSpi(string refProduit);
         Task<SpiResponse?> GetSpiAvecNomByRefAsync(string refProduit);
    }
}

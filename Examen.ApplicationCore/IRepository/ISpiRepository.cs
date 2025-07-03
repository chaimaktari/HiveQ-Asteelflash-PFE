using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.IRepository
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

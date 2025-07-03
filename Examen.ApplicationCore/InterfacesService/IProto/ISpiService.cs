using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;


namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface ISpiService
    {
        Task<(bool Success, string Message)> AjouterSpi(string refProduit, AddSpiDto dto, int userMatricule);

        Task<(bool success, bool complet)> EstCompletSpi(string refProduit);
        Task<SpiResponse?> GetSpiAvecNomByRefAsync(string refProduit);
    }

}

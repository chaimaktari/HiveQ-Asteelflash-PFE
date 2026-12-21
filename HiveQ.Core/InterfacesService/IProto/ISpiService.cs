using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;


namespace HiveQ.Core.Interfaces.IProto
{
    public interface ISpiService
    {
        Task<(bool Success, string Message)> AjouterSpi(string refProduit, AddSpiDto dto, int userMatricule);

        Task<(bool success, bool complet)> EstCompletSpi(string refProduit);
        Task<SpiResponse?> GetSpiAvecNomByRefAsync(string refProduit);
    }

}


using Asteel.ApplicationCore.Record.Proto;
using Asteel.ApplicationCore.Record.Proto.Response;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IRxService
    {

        Task<bool> AddRxAsync(AddRxDto dto, int userMatricule, string refProduit);


        Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletRx(string refProduit);
    }
}

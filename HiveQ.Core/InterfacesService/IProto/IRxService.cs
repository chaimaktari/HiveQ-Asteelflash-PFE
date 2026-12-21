
using HiveQ.Core.Record.Proto;
using HiveQ.Core.Record.Proto.Response;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IRxService
    {

        Task<bool> AddRxAsync(AddRxDto dto, int userMatricule, string refProduit);


        Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit);
        Task<(bool success, bool complet)> EstCompletRx(string refProduit);
    }
}

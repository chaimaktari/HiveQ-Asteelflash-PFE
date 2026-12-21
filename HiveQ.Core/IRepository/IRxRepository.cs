using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;


namespace HiveQ.Core.IRepository
{
    public interface IRxRepository
    {
        Task AddRxAsync(Rx rx);
       
        
        Task<bool> EstCompletRx(string refProduit);
        //pr gett liste des rx par proto
        Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit);



    }
}

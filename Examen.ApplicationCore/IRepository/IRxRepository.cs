using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;


namespace Asteel.ApplicationCore.IRepository
{
    public interface IRxRepository
    {
        Task AddRxAsync(Rx rx);
       
        
        Task<bool> EstCompletRx(string refProduit);
        //pr gett liste des rx par proto
        Task<List<RxResponse>> GetAllRxAvecNomByRefAsync(string refProduit);



    }
}

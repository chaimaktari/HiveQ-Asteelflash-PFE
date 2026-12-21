using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;

namespace HiveQ.Core.IRepository
{
    public interface IFourRepository
    {
        Task<List<Four>> GetAll();
        Task<Four?> GetById(int id);
        Task Add(Four four);
        Task Update(Four four);
        Task Delete(Four four);
        Task Save();
        Task<FourResponse?> GetFourAvecNomByRefAsync(string refProduit);
        Task<bool> EstCompletFour(string refProduit);
    }
}
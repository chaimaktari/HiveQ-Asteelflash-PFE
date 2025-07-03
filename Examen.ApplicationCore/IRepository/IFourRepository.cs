using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto.Response;
using Microsoft.EntityFrameworkCore;

namespace Asteel.ApplicationCore.IRepository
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
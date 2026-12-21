using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;

namespace HiveQ.Core.Interfaces.IProto
{
    public interface IDefautService
    {
        Task AjouterDefautAsync(string refProduit, int userMatricule, AddDefautDetecteDto dto);
        Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(int id, AddDefautDetecteDto dto);
    }
}

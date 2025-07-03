using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IDefautService
    {
        Task AjouterDefautAsync(string refProduit, int userMatricule, AddDefautDetecteDto dto);
        Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(int id, AddDefautDetecteDto dto);
    }
}

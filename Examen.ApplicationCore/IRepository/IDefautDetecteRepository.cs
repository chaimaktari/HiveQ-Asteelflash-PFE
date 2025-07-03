using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IDefautDetecteRepository
    {
        Task AjouterAsync(DefautDetectes defaut);
        Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(int id, AddDefautDetecteDto dto);
    
}
}
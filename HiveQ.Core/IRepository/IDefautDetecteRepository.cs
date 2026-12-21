using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Proto;

namespace HiveQ.Core.IRepository
{
    public interface IDefautDetecteRepository
    {
        Task AjouterAsync(DefautDetectes defaut);
        Task<List<DefautDetectes>> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(int id, AddDefautDetecteDto dto);
    
}
}
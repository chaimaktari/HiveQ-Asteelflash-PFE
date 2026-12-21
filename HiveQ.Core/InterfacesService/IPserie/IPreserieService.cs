using HiveQ.Core.Domain.Entite;
using HiveQ.Core.Record.Preserie;



namespace HiveQ.Core.Interfaces.IPserie
{
    public interface IPreserieService
    {
        Task AjouterAsync(PreserieDto dto);
        Task UpdatePreserieAsync(string refProduit, PreserieDto dto);
        Task<List<Preserie>> GetAllAsync();
        Task<Preserie?> GetByRefProduitAsync(string refProduit);
        Task SupprimerAsync(string refProduit);
        Task<bool> ExisteAsync(string refProduit);
    }

}

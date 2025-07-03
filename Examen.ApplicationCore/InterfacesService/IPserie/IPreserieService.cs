using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Preserie;



namespace Asteel.ApplicationCore.Interfaces.IPserie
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

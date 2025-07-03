using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IPdcaRepository
    {
        Task AjouterPdcaAsync(Pdca pdca);
        Task<List<Pdca>> GetPdcasByRefProduitAsync(string refProduit);
        Task<List<Pdca>> GetPdcasEnRetardAsync();
        Task<Pdca?> GetByIdAsync(int id); // Charger par Id pour Update/Delete
        Task UpdatePdcaAsync(Pdca pdca);   
        Task DeletePdcaAsync(Pdca pdca);
        Task<List<Pdca>> GetPdcasEcheanceAujourdHuiAsync();
        Task<List<Pdca>> GetAllAsync();
        //count nbr de pdca par refptoto
        Task<int> CountByRefProduitAsync(string refProduit);
        //count nbr de pdca par ref proto et etape
        Task<int> CountByRefProduitAndEtapeAsync(string refProduit, string etape);

    }
}
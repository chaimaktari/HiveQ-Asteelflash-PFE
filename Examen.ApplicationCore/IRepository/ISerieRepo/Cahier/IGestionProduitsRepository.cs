using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;

namespace Asteel.ApplicationCore.IRepository.ISerieRepo.Cahier
{
    public interface IGestionProduitsRepository
    {
        Task AjouterAsync(GestionProduits produit);
        Task<GestionProduits?> GetByIdAsync(int id);
        Task<GestionProduits?> GetByReferanceCartesAsync(string referanceCartes);
        Task<IEnumerable<GestionProduits>> GetAllAsync();
        Task SupprimerAsync(int id);
        Task MettreAJourAsync(GestionProduits produit);
    }


}

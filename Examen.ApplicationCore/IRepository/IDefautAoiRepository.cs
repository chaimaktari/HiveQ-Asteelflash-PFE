using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IDefautAoiRepository
    {
        Task MettreAJourDetectionAsync(string refProduit, List<DefautAoi> defautsDetectes);

        Task AjouterListeAsync(List<DefautAoi> defauts);
        Task<List<DefautAoi>> GetByRefProduitAsync(string refProduit);

        Task<List<DefautAoi>> GetByAoiIdAsync(int aoiId);
        Task SupprimerByAoiIdAsync(int aoiId);
    }
}

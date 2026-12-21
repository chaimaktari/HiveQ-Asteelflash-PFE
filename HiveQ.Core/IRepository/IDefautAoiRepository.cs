using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.IRepository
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

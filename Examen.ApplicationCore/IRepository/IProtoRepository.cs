using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.IRepository
{
    public interface IProtoRepository
    {
        void Ajouter(Proto proto);
        Proto ObtenirParRef(string refProduit);
        void MettreAJour(Proto proto);
        List<Proto> ObtenirTous();
         Task<Proto?> ObtenirParRefAsync(string refProduit);
        Task SupprimerProtoAsync(Proto proto);
        Task<Proto?> GetByRefProduitAsync(string refProduit);
        Task MettreAJourAsync(Proto proto);
        //pr affectation
        Task<Proto?> ObtenirParIdAsync(string refProduit);
        Task<List<Proto>> ObtenirTousLesProtos();
       

    }
}
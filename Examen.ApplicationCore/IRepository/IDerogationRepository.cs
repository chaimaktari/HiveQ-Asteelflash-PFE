using Asteel.ApplicationCore.Domain.Entite;


namespace Asteel.ApplicationCore.IRepository
{
    public interface IDerogationRepository
    {
        Task AjouterAsync(Derogation derogation);
        Task<List<Derogation>> ObtenirParRefProduitAsync(string refProduit);
        Task<List<Derogation>> ObtenirParEtapeAsync(string refProduit, string etape);
        Task<Derogation?> ObtenirParIdAsync(int DerogationReference);
        Task MettreAJourAsync(Derogation derogation);
        Task SupprimerAsync(int DerogationReference);
    }
}

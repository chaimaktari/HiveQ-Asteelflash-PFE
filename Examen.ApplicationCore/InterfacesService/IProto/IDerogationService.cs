using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Derogation;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IDerogationService
    {
        Task<bool> AjouterDerogationAsync(int userMatricule, AddDerogationDto dto);
        Task<bool> MettreAJourDerogationAsync(int derogationReference, UpdateDerogationDto dto);

        Task<bool> SupprimerDerogationAsync(int DerogationReference);
        Task<List<Derogation>> ObtenirParRefProduitAsync(string refProduit);
        Task<List<Derogation>> ObtenirParEtapeAsync(string refProduit, string etape);
        Task<Derogation?> ObtenirParIdAsync(int DerogationReference);
      //a spr
        Task<List<Derogation>> ObtenirParRefAsync(string refProduit);
       
    }
}

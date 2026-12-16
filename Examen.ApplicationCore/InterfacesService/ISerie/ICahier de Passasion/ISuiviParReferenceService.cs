using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;

namespace Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion
{
    public interface ISuiviParReferenceService
    {
        Task AjouterInitialAsync(string referanceCartes, int matricule, HttpContext context);
        Task AffecterInfosAsync(string referanceCartes, IFormFile fichierKsmart, int matricule, TimeSpan heureDebut, TimeSpan heureFin);
        Task<bool> EstShiftPrecedentCompletParLigneAsync(string ligne, TimeSpan heureActuelle);
        Task<List<SuiviParReference>> ObtenirTousAsync();
        Task<SuiviParReference?> ObtenirParReferenceAsync(string referanceCartes);
        Task SupprimerAsync(int id);
        (string actuel, string precedent, TimeSpan debutPrecedent) DetecterShiftActuel();


        Task<List<SuiviParReference>> ObtenirTousAsync(int matricule);
        Task AffecterRebutAsync(string referanceCartes, int rebut, int matricule);
        //histo
        Task<List<SuiviReferenceWithUserDto>> ObtenirParReferenceAvecUserAsync(string reference);
        Task<List<SuiviReferenceWithUserDto>> GetAllRefAsync();

    }

}

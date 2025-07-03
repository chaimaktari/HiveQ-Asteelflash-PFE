using Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Domain.Entite.serie.Asteel.ApplicationCore.Domain.Entite.serie;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Microsoft.AspNetCore.Http;

namespace Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion
{
    public interface ISuiviHoraireService
    {
       Task AjouterHoraireAsync(AddSuiviHoraireDto dto, string referanceCartes, int userMatricule, IFormFile fichierKpi);
       Task<List<SuiviHoraire>> ObtenirParReferanceAsync(string referanceCartes);
       Task SupprimerAsync(int id);
        //methode 1
        Task<List<RecordSuiviHoraire>> RegrouperParCycle1hAsync();
        //historique 
       
            Task<List<SuiviHoraireWithUserDto>> GetAllAsync();
        

    }
}

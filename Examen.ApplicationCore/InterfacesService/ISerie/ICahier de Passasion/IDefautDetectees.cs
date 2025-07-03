using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;

namespace Asteel.ApplicationCore.Interfaces.ISerie.ICahier_de_Passasion
{
    public interface IDefautDetecteSerieService
    {
        // a suppr
        Task AjouterDefautsDepuisRefProduitAsync(string refProduit, FlashImportDefautDto dto);
   
        Task AjouterDefautUniqueAsync(string refCarte, FlashImportDefautDto dto, int userMatricule);
       Task AjouterDefautsAsync(string refCarte, List<FlashImportDefautDto> dtos, int userMatricule);


    }


}

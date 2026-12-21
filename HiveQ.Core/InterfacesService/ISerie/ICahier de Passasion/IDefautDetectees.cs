using HiveQ.Core.Domain.Entite.serie.Cahier_de_passasion;
using HiveQ.Core.Record.Serie.Cahier_de_passasion;

namespace HiveQ.Core.Interfaces.ISerie.ICahier_de_Passasion
{
    public interface IDefautDetecteSerieService
    {
        // a suppr
        Task AjouterDefautsDepuisRefProduitAsync(string refProduit, FlashImportDefautDto dto);
   
        Task AjouterDefautUniqueAsync(string refCarte, FlashImportDefautDto dto, int userMatricule);
        //hethi
       Task AjouterDefautsAsync(string refCarte, List<FlashImportDefautDto> dtos, int userMatricule);

        Task SupprimerDefautAsync(int id);
        Task<List<DefautDetecteSerie>> GetByReferanceCartesAsync(string refCarte);
        
        Task<List<DefautDetecteSerie>> GetDefautsParReferenceCarteAsync(string referenceCarte);




    }


}

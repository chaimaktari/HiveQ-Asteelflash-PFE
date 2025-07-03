using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Record.Proto;

namespace Asteel.ApplicationCore.Interfaces.IProto
{
    public interface IVppService
    {

     
         Task<(bool Success, string Message)> AjouterValeurVppAsync(string refProduit, string partNumber, string valeur, string? commentaire, int userMatricule);


        (string Number, string Description)? ObtenirInfosParPartNumber(string refProduit, string partNumber);

        //pr verifier si tt les bobines sont termine !
      
        ResultatValidation? ValiderEtExtraireDepuisPlm(string refProduit, string partNumber);
        Task<bool> ExisteDansVppAsync(string refProduit, string partNumber);
        Task AjouterSansValeurAsync(string refProduit, string partNumber, string description, int userMatricule);
//hethi pr ajout comm et valeur
        Task<Vpp?> ObtenirVppAsync(string refProduit, string codeArticle);
        Task<(bool success, string message)> AjouterValeurEtCommentaireAsync(string refProduit, string refBobine, string valeur, string? commentaire, string test);

        //hethi c bn 
         Task<(bool success, bool complet)> EstComplet(string refProduit);
        Task<(bool Success, string Message)> SupprimerVpp(string refProduit, string codeArticle);

        Task<List<VppAvecNomDto>> GetAllAvecNomAsync(string refProduit);
      

    }
}

namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record FlashImportDefautDto(
     string RefComposant,
     string PartNumber,
     int Quantite,
     string Typologie,
     int NumIntervention,
     string Actions,
     string Commentaire,
         string? ImageBase64
 );


}

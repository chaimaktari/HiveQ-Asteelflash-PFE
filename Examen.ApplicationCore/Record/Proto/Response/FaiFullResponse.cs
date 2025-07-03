
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public record FaiFullResponse(
       DateTime DateFAI,
       string EtatCarte,          // string au lieu de bool pour "bonne"/"mauvaise"
       string RefProduit,
       string NomComplet,
       List<DefautFaiResponse> Defauts
   );

}

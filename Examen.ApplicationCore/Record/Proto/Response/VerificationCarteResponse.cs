
namespace Asteel.ApplicationCore.Record.Proto.Response
{//pr les details du carte 
    public record VerificationCarteResponse(
    string NomComplet,
    string RefProduit,
    string? ImageBase64,
    DateTime DateImage
);

}

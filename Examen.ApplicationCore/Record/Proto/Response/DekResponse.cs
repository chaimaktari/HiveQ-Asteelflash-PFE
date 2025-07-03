
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public record DekResponse(
      DateTime DateDek,
      string? Caisson,
      string? RefCreme,
      string? Pouchoir,
      string? Force_racle_avant,
      string? Force_racle_arriere,
      string? Vitesse_racle_avant,
      string? Vitesse_racle_arrier,
      string? Vitesse_demoulage,
      int UserMatricule,
      string RefProduit,
      string NomComplet
  );

}


namespace Asteel.ApplicationCore.Record.Preserie
{
    //UTILISER PR UPDATE ET ADD Presserie
    public record PreserieDto(
        string? RefProduit,
        string? Client,
        string? PCB,
        string? LigneProduction,
        string? LigneProductionCms,
        string? ContenueLaser,
        string? Statut
    );
}

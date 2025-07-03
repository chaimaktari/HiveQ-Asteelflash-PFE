

namespace Asteel.ApplicationCore.Record.Proto
{
    public record AddPdcaDto(
        string RefProduit,
        string Probleme,
        string Action,
        string Cause,
        DateTime Delais,
        List<string> ResponsablesNoms,
        string Etape
    );


}

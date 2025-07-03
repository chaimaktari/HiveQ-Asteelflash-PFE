

namespace Asteel.ApplicationCore.Record.Proto
{
    public record UpdatePdcaDto(
      string Probleme,
      string Action,
      DateTime Delais,
      bool EstResolue,
      List<string> ResponsablesNoms
  );

}

using Asteel.ApplicationCore.Domain.Entite;

namespace Asteel.ApplicationCore.Record.Proto
{
    public record AddAoiDto(
    string Carte_model,
    bool Tracabilite,
    bool Prog_valide,
    bool Defaut,
    List<DefautAoi>? Defauts
  );
    
}

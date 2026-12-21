using HiveQ.Core.Domain.Entite;

namespace HiveQ.Core.Record.Proto
{
    public record AddAoiDto(
    string Carte_model,
    bool Tracabilite,
    bool Prog_valide,
    bool Defaut,
    List<DefautAoi>? Defauts
  );
    
}

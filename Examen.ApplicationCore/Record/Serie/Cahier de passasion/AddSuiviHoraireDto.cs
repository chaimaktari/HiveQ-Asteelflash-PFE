

namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record AddSuiviHoraireDto(
    int SuiviParReferenceId,
    
    TimeSpan HeureDebut,
    TimeSpan HeureFin,
    int Quantite,
    int Defauts
   
);

}

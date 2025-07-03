
namespace Asteel.ApplicationCore.Record.Proto
{//pr affichage de pdca
    public record PdcaDto(
      int Id,                // L'Id unique du problème (pour le retrouver)
      string Probleme,        // La description du problème
      string Action,          // L'action corrective
      DateTime Delais,        // Le délai prévu
      string Cause,
      bool EstResolue,        // Est-ce que le problème est corrigé
      string NomPilote,        // Le nom de la personne qui a déclaré (Pas dans Add)
   string ResponsablesNom
        );

}

using Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion;

namespace Asteel.ApplicationCore.Record.Serie.historique
{
    public record SuiviReferenceWithUserDto
    {
        public int Id { get; set; }
        public string? ReferanceCartes { get; set; } 
        public DateTime DateImport { get; set; }
        public int Matricule { get; set; }  // Changer de MatriculeUtilisateur à Matricule
         public string NomComplet { get; set; }
        public TimeSpan HeureDebut { get; set; }
        public TimeSpan HeureFin { get; set; }
        public string? ligne { get; set; }  // Changer de Ligne à ligne
        public decimal PPM { get; set; }
        public decimal PPM_Composant { get; set; }
        public decimal FPY { get; set; }

        public List<DefautDetecteDto>? Defauts { get; set; }
    }
}

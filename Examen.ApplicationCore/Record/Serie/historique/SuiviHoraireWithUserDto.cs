

namespace Asteel.ApplicationCore.Record.Serie.historique
{
 
        public class SuiviHoraireWithUserDto
        {
            public string ReferanceCartes { get; set; } = string.Empty;
            public string? NomComplet { get; set; } // nom de l’utilisateur (lié via SuiviParReference)
            public TimeSpan HeureDebut { get; set; }
            public TimeSpan HeureFin { get; set; }
            public int Quantite { get; set; }
            public int Defauts { get; set; }
            public decimal PPM { get; set; }
            public decimal PPMCarte { get; set; }
            public decimal FPY { get; set; }
            public DateTime DateImport { get; set; } // optionnel si tu veux filtrer
        }

    
}

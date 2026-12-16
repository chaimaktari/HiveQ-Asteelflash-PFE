using Asteel.ApplicationCore.Domain.Entite.ScoreCard;
using Asteel.ApplicationCore.InterfacesService.ScoreCard;
using Examen.ApplicationCore.Domain.Entite;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Entities
{
    [Table("AuditFlash")]

    public class AuditFlash
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public DateTime DateAudit { get; set; }

        // Calculés en base, mais requis côté C#
        public int Annee { get; set; }
        public int Semaine { get; set; }
        public int Mois { get; set; }

        public string? Shift { get; set; }  // ex : "Matin", "Après-midi", "Nuit"
        public string? Ligne { get; set; }

        // FK vers User (Auditeur)
        [ForeignKey("User")]
        public int Matricule { get; set; }
        public User? User { get; set; }

        // -----------------------------
        // 1. Documentation
        public bool? Doc1_1 { get; set; }
        public bool? Doc1_2 { get; set; }
        public bool? Doc1_3 { get; set; }
        public bool? Doc1_4 { get; set; }
        public bool? Doc1_5 { get; set; }
        public bool? Doc1_6 { get; set; }
        public bool? Doc1_7 { get; set; }

        // 2. Qualification
        public bool? Qual2_1 { get; set; }
        public bool? Qual2_2 { get; set; }
        public bool? Qual2_3 { get; set; }

        // 3. Matière
        public bool? Mat3_1 { get; set; }
        public bool? Mat3_2 { get; set; }
        public bool? Mat3_3 { get; set; }
        public bool? Mat3_4 { get; set; }
        public bool? Mat3_5 { get; set; }
        public bool? Mat3_6 { get; set; }
        public bool? Mat3_7 { get; set; }
        public bool? Mat3_8 { get; set; }
        public bool? Mat3_9 { get; set; }

        // 4. Protection et sécurité
        public bool? Secu4_1 { get; set; }
        public bool? Secu4_2 { get; set; }
        public bool? Secu4_3 { get; set; }
        public bool? Secu4_4 { get; set; }
        public bool? Secu4_5 { get; set; }
        public bool? Secu4_6 { get; set; }

        // 5. Maîtrise qualité
        public bool? Qual5_1 { get; set; }
        public bool? Qual5_2 { get; set; }
        public bool? Qual5_3 { get; set; }
        public bool? Qual5_4 { get; set; }
        public bool? Qual5_5 { get; set; }
        public bool? Qual5_6 { get; set; }
        public bool? Qual5_7 { get; set; }
        public bool? Qual5_8 { get; set; }
        public bool? Qual5_9 { get; set; }
        public bool? Qual5_10 { get; set; }

        // 6. ESD
        public bool? Esd6_1 { get; set; }
        public bool? Esd6_2 { get; set; }
        public bool? Esd6_3 { get; set; }
        public bool? Esd6_4 { get; set; }

        // 7. Moyens
        public bool? Moy7_1 { get; set; }
        public bool? Moy7_2 { get; set; }
        public bool? Moy7_3 { get; set; }
        public bool? Moy7_4 { get; set; }
        public bool? Moy7_5 { get; set; }

        // 8. 5S
        public bool? Cinq8_1 { get; set; }
        public bool? Cinq8_2 { get; set; }
        public bool? Cinq8_3 { get; set; }
        public bool? Cinq8_4 { get; set; }
        public bool? Cinq8_5 { get; set; }
        public bool? Cinq8_6 { get; set; }
        public bool? Cinq8_7 { get; set; }



        public List<ActionCorrectiveAudit>? ActionsCorrectives { get; set; }

        public DateTime DateCreation { get; set; } = DateTime.Now;
    }
}

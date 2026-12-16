using Asteel.ApplicationCore.InterfacesService.ScoreCard;

namespace Asteel.ApplicationCore.Record.ScoreCard
{
    public record UpdateAuditFlashDto
    {
        public int Annee { get; set; }
        public int Mois { get; set; }
        public int Jour { get; set; }     // obligatoire
        public string Ligne { get; set; }

        // Tous les booléens de l’audit (Doc1_1 à Cinq8_7)
        public bool? Doc1_1 { get; set; }
        public bool? Doc1_2 { get; set; }
        public bool? Doc1_3 { get; set; }
        public bool? Doc1_4 { get; set; }
        public bool? Doc1_5 { get; set; }
        public bool? Doc1_6 { get; set; }
        public bool? Doc1_7 { get; set; }

        public bool? Qual2_1 { get; set; }
        public bool? Qual2_2 { get; set; }
        public bool? Qual2_3 { get; set; }

        public bool? Mat3_1 { get; set; }
        public bool? Mat3_2 { get; set; }
        public bool? Mat3_3 { get; set; }
        public bool? Mat3_4 { get; set; }
        public bool? Mat3_5 { get; set; }
        public bool? Mat3_6 { get; set; }
        public bool? Mat3_7 { get; set; }
        public bool? Mat3_8 { get; set; }
        public bool? Mat3_9 { get; set; }

        public bool? Secu4_1 { get; set; }
        public bool? Secu4_2 { get; set; }
        public bool? Secu4_3 { get; set; }
        public bool? Secu4_4 { get; set; }
        public bool? Secu4_5 { get; set; }
        public bool? Secu4_6 { get; set; }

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

        public bool? Esd6_1 { get; set; }
        public bool? Esd6_2 { get; set; }
        public bool? Esd6_3 { get; set; }
        public bool? Esd6_4 { get; set; }

        public bool? Moy7_1 { get; set; }
        public bool? Moy7_2 { get; set; }
        public bool? Moy7_3 { get; set; }
        public bool? Moy7_4 { get; set; }
        public bool? Moy7_5 { get; set; }

        public bool? Cinq8_1 { get; set; }
        public bool? Cinq8_2 { get; set; }
        public bool? Cinq8_3 { get; set; }
        public bool? Cinq8_4 { get; set; }
        public bool? Cinq8_5 { get; set; }
        public bool? Cinq8_6 { get; set; }
        public bool? Cinq8_7 { get; set; }

        public List<ActionCorrectiveAuditDto>? ActionsCorrectives { get; set; }
    }

}

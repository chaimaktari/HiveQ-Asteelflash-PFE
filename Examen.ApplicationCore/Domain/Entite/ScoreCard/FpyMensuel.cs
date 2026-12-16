using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;


namespace Asteel.ApplicationCore.Domain.Entite.ScoreCard
{
    [Table("FpyMensuel")]
    public class FpyMensuel
    {
        public int Id { get; set; }
        public string? Ligne { get; set; }
        public int Annee { get; set; }
        public int Mois { get; set; }
        public int GoodPcb { get; set; }
        public int TotalCartes { get; set; }
        [Column(TypeName = "decimal(18,3)")]
        public decimal Fpy { get; set; }
    }

}

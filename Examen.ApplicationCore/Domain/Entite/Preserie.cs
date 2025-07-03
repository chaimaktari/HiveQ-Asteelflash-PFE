using Examen.ApplicationCore.Domain.Entite;
using System.ComponentModel.DataAnnotations;


namespace Asteel.ApplicationCore.Domain.Entite
{
    public class Preserie
    {
        [Key]
        public int Id { get; set; }

        public string? RefProduit { get; set; } 
        public string Client { get; set; } = string.Empty;
        public string PCB { get; set; } = string.Empty;
        public string? LigneProduction { get; set; }
        public string? LigneProductionCms { get; set; }

        public DateTime DateMigration { get; set; } = DateTime.Now;

        public int UserMatricule { get; set; }
        public User? User { get; set; } // navigation optionnelle
    }

}

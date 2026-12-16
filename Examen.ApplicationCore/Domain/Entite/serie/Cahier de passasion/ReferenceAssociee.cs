using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion
{
    [Table("ReferenceAssociee")]
    public class ReferenceAssociee
    {
        public int Id { get; set; }
        public string Ref { get; set; } = string.Empty;
        public string PartNumber { get; set; } = string.Empty;

        // Clé étrangère vers GestionProduits
        public int GestionProduitsId { get; set; }
        // 🔗 Navigation inverse
        public GestionProduits? GestionProduits { get; set; }

    }
}

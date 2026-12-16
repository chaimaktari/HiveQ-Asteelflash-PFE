using System.ComponentModel.DataAnnotations.Schema;

namespace Asteel.ApplicationCore.Domain.Entite.serie.Cahier_de_passasion
{
    [Table("GestionProduits")]
    public class GestionProduits
    {
      public int Id { get; set; }
      public string ReferanceCartes { get; set; } = string.Empty;
        // Liste des références associées
      public ICollection<ReferenceAssociee> ReferencesAssociees { get; set; } = new List<ReferenceAssociee>();
    }
}

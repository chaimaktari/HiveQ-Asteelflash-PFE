
namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{
    public record ImportProduitsDto
    {
        public List<AddProduitDto> Produits { get; set; } = new();
    }
}

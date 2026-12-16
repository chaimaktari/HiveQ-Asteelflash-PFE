namespace Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion
{//gestion produit
    public record AddProduitDto
    {
        public string ReferanceCartes { get; set; } = string.Empty;
        public List<ReferenceDto> References { get; set; } = new();
    }
}


using Microsoft.AspNetCore.Http;

namespace Asteel.ApplicationCore.Record.Derogation
{
    public record AddDerogationDto
    {
        public int? DerogationReference { get; set; }
        public string? DerogationSujet { get; set; }
        public string? DerogationFichierPath { get; set; }
        public string RefProduit { get; set; } = string.Empty;
        public DateTime DateDerogation { get; set; }
        public string Etape { get; set; } = string.Empty;
        public IFormFile? Fichier { get; set; }
        public string? NomComplet { get; set; }


    }

}
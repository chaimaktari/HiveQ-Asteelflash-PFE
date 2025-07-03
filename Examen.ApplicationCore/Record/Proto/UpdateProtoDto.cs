namespace Asteel.ApplicationCore.Record.Proto
{
    public record UpdateProtoDto
    {
       

        public string? Client { get; set; }
        public DateTime? Date { get; set; }
        public string? LigneProduction { get; set; }
        public string? LigneProductionCms { get; set; }
        public string? PCB { get; set; }
        public string? ContenueLaser { get; set; }

        // facultatif, si tu veux autoriser des updates de ces champs aussi :
  
        public bool? Reunion { get; set; }
        public string? Commentaire { get; set; }
        public string? Statut { get; set; }

    }

}
namespace Asteel.ApplicationCore.Record.Proto.Response
{
    public record DefautAoiDto
    {
        public string? Repere_Topo { get; set; }
        public string? Defaut { get; set; }
        public string? Position { get; set; }

        public bool EstDetecte { get; set; }
    }
}

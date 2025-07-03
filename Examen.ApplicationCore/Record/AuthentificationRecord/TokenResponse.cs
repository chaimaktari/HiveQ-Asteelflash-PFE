namespace Asteel.ApplicationCore.Record.AuthentificationRecord
{
    public record TokenResponse
    {
        public string? TokenString { get; set; }
        public DateTime ValidTo { get; set; }
    }
}

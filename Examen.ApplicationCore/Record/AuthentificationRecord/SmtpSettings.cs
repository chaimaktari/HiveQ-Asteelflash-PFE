
namespace Asteel.ApplicationCore.Record.AuthentificationRecord
{
    public record SmtpSettings
    {
        public string? SmtpServer { get; init; }
        public int SmtpPort { get; init; }
        public string? SenderEmail { get; init; }
        public string? SenderPassword { get; init; }
        public bool EnableSsl { get; init; }
    }
}



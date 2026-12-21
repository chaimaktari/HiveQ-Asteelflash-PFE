namespace HiveQ.Core.Record.AuthentificationRecord
{
    public record Message
    (List<string> To, string Subject, string Content, byte[]? Attachment = null);
}
using System.Text.Json.Serialization;
namespace HiveQ.Core.Record.AuthentificationRecord
{
    public record SignUpDto(
        string Nom,
        string Prenom,
        int Matricule,
        string Email,
        [property: JsonPropertyName("MotDePasse")]
        string MotDePasse,
        string ConfirmPassword,
        string Role);
}

using System.ComponentModel.DataAnnotations;
namespace Asteel.ApplicationCore.Record.AuthentificationRecord
{
    public record ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; init; }
    }
}
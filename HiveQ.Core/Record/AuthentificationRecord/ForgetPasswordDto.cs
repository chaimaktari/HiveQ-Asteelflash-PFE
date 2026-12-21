using System.ComponentModel.DataAnnotations;
namespace HiveQ.Core.Record.AuthentificationRecord
{
    public record ForgetPasswordDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; init; }
    }
}
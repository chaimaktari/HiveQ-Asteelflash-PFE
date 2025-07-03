namespace Asteel.ApplicationCore.Record.AuthentificationRecord
{
        public record UpdateUserDto
        {
            public string Nom { get; set; } = string.Empty;
            public string Prenom { get; set; } = string.Empty;
            public string Role { get; set; } = string.Empty;
        }
    }
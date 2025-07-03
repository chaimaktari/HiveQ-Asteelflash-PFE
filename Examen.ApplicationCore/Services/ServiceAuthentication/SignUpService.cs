using Examen.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Repository;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Logging;
using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using System.Security.Claims;
public class SignUpService : ISignUpService
{
    private readonly IUserRepository _userRepository;
    private readonly ILogger<SignUpService> _logger;

    public SignUpService(IUserRepository userRepository, ILogger<SignUpService> logger)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }


    public async Task<bool> SignUpAsync(SignUpDto dto)
    {
        // Vérifier si le matricule est déjà utilisé
        var existingUser = await _userRepository.GetByMatriculeAsync(dto.Matricule);
        if (existingUser != null)
        {
            _logger.LogWarning($"Tentative d'inscription avec un matricule déjà utilisé : {dto.Matricule}");
            throw new InvalidOperationException("Ce matricule est déjà utilisé.");
        }

        // Vérifier la correspondance des mots de passe
        if (dto.MotDePasse != dto.ConfirmPassword)
        {
            _logger.LogWarning($"Mots de passe non correspondants pour le matricule : {dto.Matricule}");
            throw new InvalidOperationException("Les mots de passe ne correspondent pas.");
        }

        // Hachage du mot de passe
        var hashedPassword = HashPassword(dto.MotDePasse);

        // Création de l'utilisateur
        var newUser = new User
        {
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Matricule = dto.Matricule,
            Email = dto.Email,
            MotDePasse = hashedPassword,
            Role = dto.Role
        };

        // Sauvegarde en base de données
        try
        {
            await _userRepository.AddAsync(newUser);
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur lors de l'enregistrement de l'utilisateur : {ex.Message}");
            throw new InvalidOperationException("Une erreur est survenue lors de l'inscription de l'utilisateur.");
        }

        _logger.LogInformation($"Utilisateur inscrit avec succès : {dto.Matricule}");
        return true;
    }

    //par admin
    public async Task<bool> SignUpByUserAsync(SignUpDto dto, ClaimsPrincipal userPrincipal)
    {
        // ✅ Vérifier le rôle via les claims
        var role = userPrincipal.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;

        if (role != "ADMIN" && (role == null || !role.StartsWith("ING")))
            throw new UnauthorizedAccessException("Seuls les ADMIN ou INGÉNIEURS peuvent ajouter un utilisateur.");

        // ✅ Vérifier si le matricule à ajouter existe déjà
        var existingUser = await _userRepository.GetByMatriculeAsync(dto.Matricule);
        if (existingUser != null)
            throw new InvalidOperationException("Ce matricule est déjà utilisé.");

        // ✅ Vérifier mot de passe
        if (dto.MotDePasse != dto.ConfirmPassword)
            throw new InvalidOperationException("Les mots de passe ne correspondent pas.");

        // ✅ Créer le nouvel utilisateur
        var newUser = new User
        {
            Matricule = dto.Matricule,
            Nom = dto.Nom,
            Prenom = dto.Prenom,
            Email = dto.Email,
            MotDePasse = HashPassword(dto.MotDePasse),
            Role = dto.Role
        };

        try
        {
            await _userRepository.AddAsync(newUser);
            _logger.LogInformation($"[AJOUT] Nouvel utilisateur ajouté : {dto.Matricule}");
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError($"Erreur ajout utilisateur : {ex.Message}");
            throw new InvalidOperationException("Une erreur est survenue lors de l'ajout de l'utilisateur.");
        }
    }




    private string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToBase64String(hashedBytes);
    }
}
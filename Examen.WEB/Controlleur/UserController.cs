using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Asteel.ApplicationCore.Record.Presence;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[Authorize(Policy = "JwtPolicy")]
[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpPut("update/{matricule}")]
    public async Task<IActionResult> UpdateUser(int matricule, [FromBody] UpdateUserDto dto)

    {

        if (string.IsNullOrWhiteSpace(dto.Nom) || string.IsNullOrWhiteSpace(dto.Prenom) || string.IsNullOrWhiteSpace(dto.Role))
            return BadRequest(new { success = false, message = "❌ Champs invalides." });

        var success = await _userService.UpdateUserAsync(matricule, dto.Nom, dto.Prenom, dto.Role);

        if (!success)
            return NotFound(new { success = false, message = "❌ Utilisateur introuvable." });

        return Ok(new { success = true, message = "✅ Utilisateur mis à jour." });
    }
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    [HttpGet("responsables/ingenieurs")]
    public async Task<IActionResult> GetIngenieurs()
    {
        var users = await _userService.GetIngenieursAsync();
        var result = users.Select(u => new
        {
            u.Matricule,
            NomComplet = u.nom + " " + u.prenom
        });

        return Ok(result);
    }
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpGet("{refProduit}/utilisateurs-affectes")]
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public async Task<IActionResult> GetUtilisateursAffectes(string refProduit)
    {
        var utilisateurs = await _userService.GetUtilisateursAffectesAsync(refProduit);

        if (utilisateurs == null || utilisateurs.Count == 0)
            return NotFound("❌ Aucun utilisateur affecté.");

        return Ok(utilisateurs.Select(u => new
        {
            u.Matricule,
            u.Nom,
            u.Prenom,
            u.Email,
            u.Role,
            statut = u.StatutAffectationPourProto?.ToString() ?? "EN_ATTENTE"

        }));
    }
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpPost("ajouter-absence")]
    public async Task<IActionResult> AjouterListe([FromBody] List<AddAbsenceDto> absences)
    {
        if (absences == null || !absences.Any())
            return BadRequest("❌ Liste vide");

        var success = await _userService.AjouterListeAsync(absences);

        return success ? Ok("✅ Enregistrement réussi.") : StatusCode(500, "❌ Erreur serveur.");
    }
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [HttpPut("accepter")]
    public async Task<IActionResult> Accepter([FromBody] AffectationDto dto)
    {
        var result = await _userService.AccepterAffectationAsync(dto.Matricule, dto.RefProduit);
        return result ? Ok() : BadRequest("Affectation introuvable ou déjà traitée.");
    }


    [Authorize(AuthenticationSchemes = "Bearer,Cookies")]
    [HttpPut("refuser")]
    public async Task<IActionResult> Refuser([FromBody] AffectationDto dto)
    {
        var result = await _userService.RefuserAffectationAsync(dto.RefProduit, dto.Matricule);
        return result ? Ok() : BadRequest("Affectation introuvable ou déjà traitée.");
    }


}

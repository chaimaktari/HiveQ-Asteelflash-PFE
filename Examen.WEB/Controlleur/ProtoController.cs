using Asteel.ApplicationCore.Interfaces.IAuthentication;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Humanizer;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Asteel.Examen.WEB.Controllers
{
    [ApiController]
    [Route("a/protos")]
    [Authorize(Policy = "JwtPolicy")]

    public class ProtoController : ControllerBase
    {
        private readonly IProtoService _protoService;
        private readonly IWebHostEnvironment _env;
        private readonly IUserService _userService;

        public ProtoController(IProtoService protoService, IWebHostEnvironment env, IUserService userService)
        {
            _protoService = protoService;
            _env = env;
              _userService = userService;

        }
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        [HttpPost("addProto")]

        public IActionResult AjouterProto([FromBody] AddProtoDto protoDto)
        {
            if (protoDto == null)
            {
                return BadRequest("Données du prototype manquantes.");
            }

            // Vérifier si la référence produit existe déjà
            var existingProto = _protoService.ObtenirProtoParRef(protoDto.RefProduit);
            if (existingProto != null)
            {
                return Conflict("Un prototype avec cette référence produit existe déjà.");
            }

            _protoService.AjouterProto(protoDto);

            return Ok($"Prototype {protoDto.RefProduit} ajouté avec succès.");
        }

        [Authorize(AuthenticationSchemes = "Bearer,Cookies")]
       // [Authorize(Roles = "ADMIN,ING_QUALITE")]
        [HttpPut("{refProduit}/validerProto")]
        public async Task<IActionResult> ValiderPrototype(
    string refProduit,
    [FromForm] bool Reunion,
    [FromForm] string? Commentaire,
    [FromForm] int? DerogationReference,
    [FromForm] string? DerogationSujet,
    [FromForm] IFormFile fichierPLM,
    [FromForm] IFormFile fichierPRG,
    [FromForm] IFormFile? FichierPdf)
        {   string nomFichierPLM = Path.GetFileNameWithoutExtension(fichierPLM.FileName);
            string nomFichierPRG = Path.GetFileNameWithoutExtension(fichierPRG.FileName);
            string extraireSuffixe(string nom) =>
            nom.Contains("_") ? nom.Substring(nom.IndexOf("_") + 1).Trim() : nom.Trim();

            string suffixePLM = extraireSuffixe(nomFichierPLM);
            string suffixePRG = extraireSuffixe(nomFichierPRG);

            if (!suffixePLM.Equals(suffixePRG, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest("❌ Les noms des fichiers PLM et PRG doivent être identiques après le préfixe.");
            }

            if (string.IsNullOrWhiteSpace(refProduit) || fichierPLM == null || fichierPRG == null)
                return BadRequest("❌ Référence produit ou fichiers PLM/PRG manquants.");

            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non authentifié.");

            try
            {
                string dossierProto = Path.Combine(_env.WebRootPath, "Uploads", refProduit);
                if (!Directory.Exists(dossierProto))
                    Directory.CreateDirectory(dossierProto);

                string cheminPLM = Path.Combine(dossierProto, $"PLM_{refProduit}.xlsx");
                string cheminPRG = Path.Combine(dossierProto, $"PRG_{refProduit}.xlsx");
                string? cheminRelatif = null;

            
                await using (var stream = new FileStream(cheminPLM, FileMode.Create))
                    await fichierPLM.CopyToAsync(stream);

                await using (var stream = new FileStream(cheminPRG, FileMode.Create))
                    await fichierPRG.CopyToAsync(stream);

              
                if (FichierPdf != null)
                {
                    string cheminPDF = Path.Combine(dossierProto, $"Derogation_{refProduit}.pdf");
                    await using (var stream = new FileStream(cheminPDF, FileMode.Create))
                        await FichierPdf.CopyToAsync(stream);

                    cheminRelatif = Path.Combine("/Uploads", refProduit, $"Derogation_{refProduit}.pdf").Replace("\\", "/");
                }
                if (!_protoService.ValiderPrototype(
                    refProduit,
                    Reunion,
                    cheminPLM,
                    cheminPRG,
                    Commentaire ?? string.Empty,
                    DerogationReference ?? 0,
                    DerogationSujet ?? string.Empty,
                    cheminRelatif ?? string.Empty,
                    userMatricule,
                    out string messageErreur))
                {
                    return BadRequest(messageErreur);
                }

               return Ok(new { message = $"✅ Prototype {refProduit} validé avec succès." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Erreur serveur : {ex.Message}");
            }
        }

      /* a suppr
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
[HttpPost("{refProduit}/affecter-utilisateurs")]
public async Task<IActionResult> AffecterUtilisateurs(string refProduit, [FromBody] List<int> matricules)
{
    if (string.IsNullOrWhiteSpace(refProduit) || matricules == null || !matricules.Any())
        return BadRequest("❌ RefProduit ou liste de matricules invalide.");

    // Récupérer le matricule de l'utilisateur connecté
    var matriculeConnecte = User.FindFirst("matricule")?.Value;
    if (string.IsNullOrEmpty(matriculeConnecte) || !int.TryParse(matriculeConnecte, out int matriculeAffecteur))
        return Unauthorized("❌ Utilisateur non authentifié.");

    var success = await _protoService.AffecterUtilisateursAsync(refProduit, matricules, matriculeAffecteur);
    if (!success)
        return NotFound("❌ Prototype non trouvé ou erreur lors de l'affectation.");

    // Optionnel : retourner le nom de l'affecteur dans la réponse
    var nomAffecteur = await _userService.GetNomByMatriculeAsync(matriculeAffecteur);
    
    return Ok(new { 
        message = "✅ Utilisateurs affectés au prototype avec succès.",
        affectePar = nomAffecteur 
    });
}
      */
        [HttpDelete("supprimer/{refProduit}")]
        public async Task<IActionResult> SupprimerProto(string refProduit)
        {
            var resultat = await _protoService.SupprimerProtoAsync(refProduit);
            if (!resultat)
                return NotFound("❌ Prototype non trouvé.");

           
            string dossierProto = Path.Combine(Directory.GetCurrentDirectory(), "Uploads", refProduit);
             
            try
            {
                if (Directory.Exists(dossierProto))
                {
                    Directory.Delete(dossierProto, recursive: true);
                }
                await _protoService.SupprimerProtoAsync(refProduit);

                return Ok("✅ Prototype et fichiers associés supprimés avec succès.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Erreur lors de la suppression : {ex.Message}");
            }
        }

        //avec nom externe 
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpPost("{refProduit}/affecter-utilisateurs")]
        public async Task<IActionResult> AffecterUtilisateurs(string refProduit, [FromBody] AffectationRequestDto request)
        {
            if (string.IsNullOrWhiteSpace(refProduit) || request.Utilisateurs == null || !request.Utilisateurs.Any())
                return BadRequest("❌ Données invalides.");

            var matriculeConnecte = User.FindFirst("matricule")?.Value;
            if (string.IsNullOrEmpty(matriculeConnecte) || !int.TryParse(matriculeConnecte, out int matriculeAffecteur))
                return Unauthorized("❌ Utilisateur non authentifié.");

            var success = await _protoService.AffecterUtilisateursAsync(refProduit, request.Utilisateurs, matriculeAffecteur, request.NomExterne);

            if (!success)
                return NotFound("❌ Prototype non trouvé ou erreur.");

            var nomAffecteur = await _userService.GetNomByMatriculeAsync(matriculeAffecteur);
            return Ok(new { message = "✅ Affectation réussie.", affectePar = nomAffecteur });
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

        [HttpGet("{refProduit}/noms-externes")]
        public async Task<IActionResult> GetNomsExternesGlobaux(string refProduit)
        {
            var nomsExternes = await _protoService.ObtenirNomsExternesGlobauxAsync(refProduit);

            if (nomsExternes == null || !nomsExternes.Any())
                return NotFound("❌ Aucun nom externe trouvé.");

            return Ok(nomsExternes);
        }



        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpGet("details/{refProduit}")]
        public async Task<IActionResult> GetDetailProto(string refProduit)
        {
            try
            {
                var result = await _protoService.GetDetailProtoAsync(refProduit);

                if (result == null)
                    return NotFound($"❌ Aucun prototype trouvé pour la référence : {refProduit}");

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"❌ Erreur serveur : {ex.Message}");
            }
        }

        [HttpPut("update/{refProduit}")]
        public async Task<IActionResult> UpdateProto([FromRoute] string refProduit, [FromBody] UpdateProtoDto dto)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                return Unauthorized("Utilisateur non authentifié.");
            }
            await _protoService.UpdateProtoAsync(refProduit, dto, matricule);

            return Ok(new { message = "✅ Prototype mis à jour avec succès." });
        }

        [HttpPut("migrer/{refProduit}")]
        public async Task<IActionResult> MigrerVersPreserie(string refProduit)
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int matricule))
            {
                return Unauthorized("❌ Utilisateur non authentifié.");
            }

            var (success, message) = await _protoService.MigrerVersPreserieAsync(refProduit, matricule);

            if (success)
                return Ok(new { message });

            return BadRequest(new { message });
        }
        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
        [HttpGet("all")]
        public async Task<IActionResult> GetAllUsers()
        {
            var users = await _userService.GetAllUsersAsync();

            if (users == null || !users.Any())
                return NotFound("❌ Aucun utilisateur trouvé.");

            var result = users.Select(u => new
            {
                u.Matricule,
                u.Nom,
                u.Prenom,
                u.Email,
                u.Role,
                NomExterne = u.NomExterneAffectation
            });

            return Ok(result);
        }

        [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

        [HttpGet("by-nom-prenom")]
        [Authorize(Roles = "ADMIN,ING_QUALITE")]
        public async Task<IActionResult> GetByNomPrenom([FromQuery] string nomPrenom)
        {
            if (string.IsNullOrWhiteSpace(nomPrenom))
                return BadRequest("❌ Nom complet invalide.");

            var user = await _userService.FindByNomPrenomAsync(nomPrenom);
            if (user == null)
                return NotFound("❌ Utilisateur introuvable.");

            return Ok(new
            {
                user.Matricule,
                user.Nom,
                user.Prenom,
                user.Email,
                user.Role
            });
        }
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
                NomExterne = u.NomExterneAffectation 
            }));
        }


    }
}
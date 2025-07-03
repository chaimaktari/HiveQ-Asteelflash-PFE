using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Examen.WEB.Controlleur
{
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]

    // [Authorize(Policy = "JwtPolicy")]
    [ApiController]
    [Route("api/kpi")]
    public class KpiController : ControllerBase
    {
        private readonly IKpiService _service;
        private readonly IWebHostEnvironment _env;

        public KpiController(IKpiService service, IWebHostEnvironment env)
        {
            _service = service;
            _env = env;
        }

        // 🔽 Endpoint pour upload + extraire + sauvegarder
        [HttpPost("upload/{refProduit}")]
        public async Task<IActionResult> Upload(string refProduit, IFormFile fichier)
        {
            if (fichier == null || fichier.Length == 0)
                return BadRequest(new { message = "❌ Aucun fichier reçu." });

            if (string.IsNullOrWhiteSpace(refProduit))
                return BadRequest(new { message = "❌ Référence du produit manquante." });

            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized(new { message = "❌ Utilisateur non authentifié." });

            try
            {
                // 📁 Créer dossier d’upload s’il n’existe pas
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadsPath);

                // 🔐 Sécuriser le nom du fichier
                var safeName = $"{Path.GetFileNameWithoutExtension(fichier.FileName)}_{Guid.NewGuid()}{Path.GetExtension(fichier.FileName)}";
                var fullPath = Path.Combine(uploadsPath, safeName);

                // 💾 Sauvegarde du fichier sur le serveur
                using (var stream = new FileStream(fullPath, FileMode.Create))
                    await fichier.CopyToAsync(stream);

                // 🧠 Analyse & enregistrement des KPI
                var kpi = await _service.AjouterKpiDepuisFichierAsync(fullPath, userMatricule, refProduit);

                return Ok(new
                {
                    message = "✅ KPI extrait et sauvegardé.",
                    kpi.RefProduit,
                    kpi.CartesProduites,
                    kpi.CartesControlees,
                    kpi.CartesEnDefaut,
                    kpi.PpmComposant,
                    kpi.Ppm,
                    kpi.Fpy,
                    kpi.Yield
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"❌ Erreur : {ex.Message}" });
            }
        }

        [HttpPost("add")]
        public async Task<IActionResult> Ajouter([FromBody] KPI kpi)
        {
            var claim = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier);
            if (claim == null || !int.TryParse(claim.Value, out int userMatricule))
                return Unauthorized("❌ Utilisateur non authentifié.");

            kpi.UserMatricule = userMatricule;
            kpi.DateMesure = DateTime.UtcNow;
           

            try
            {
                await _service.AjouterKpiAsync(kpi);
                return Ok(new { message = "✅ KPI ajouté en base." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = $"❌ Erreur lors de l'ajout : {ex.Message}" });
            }
        }


        // 🔼 Endpoint pour voir les KPI
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
        {
            var data = await _service.GetAllKpiAsync();
            return Ok(data);
        }
    }



}

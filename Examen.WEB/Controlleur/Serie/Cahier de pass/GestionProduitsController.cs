using Asteel.ApplicationCore.InterfacesService.ISerie.ICahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.Cahier_de_passasion;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Examen.WEB.Controlleur.Serie.Cahier_de_pass
{
    // [Authorize(Policy = "JwtPolicy")]
    [Authorize(AuthenticationSchemes = CookieAuthenticationDefaults.AuthenticationScheme)]
    [Route("api/gestionproduits")]
    [ApiController]
    public class GestionProduitsController : ControllerBase
    {
        private readonly IGestionProduitsService _service;

        public GestionProduitsController(IGestionProduitsService service)
        {
            _service = service;
        }
        //fasa5
       // [HttpGet("produits/allp")]
        public async Task<IActionResult> GetAll()
        {
            var produits = await _service.GetAllAsync();
            return Ok(produits);
        }
        //c bn
        [HttpGet("produits/all")]
        public async Task<IActionResult> GetAllProduitsAvecReferences()
        {
            var produits = await _service.GetAllAvecReferencesAsync();
            return Ok(produits);
        }

        //fasa5
        [HttpGet("by-ref/{referanceCartes}")]
        public async Task<IActionResult> GetReferencesByReferanceCartes(string referanceCartes)
        {
            var references = await _service.GetReferencesByReferanceCartesAsync(referanceCartes);

            if (!references.Any())
                return NotFound($"Aucune référence trouvée pour : {referanceCartes}");

            return Ok(references);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var produit = await _service.GetByIdAsync(id);
            if (produit == null)
                return NotFound();

            return Ok(produit);
        }
     
       
        [HttpPost("add")]
        //pr add une refCartes avec ref associes
        public async Task<IActionResult> AjouterProduit([FromBody] AddProduitDto dto)
        {
            await _service.AjouterAvecReferencesAsync(dto);
            return Ok(new { message = "✅ Produit ajouté avec succès." });
        }

        //pr methode excel
        [HttpPost("{referanceCartes}/add-multiple")]
        public async Task<IActionResult> AjouterPlusieursReferences(string referanceCartes, [FromBody] AddMultipleReferencesDto dto)
        {
            await _service.AjouterReferencesAsync(referanceCartes, dto.References);
            return Ok(new { message = $"✅ Références ajoutées à {referanceCartes}" });
        }
        //pr lire fichier excel et sav auto 

        [HttpPost("import-multiple")]
        public async Task<IActionResult> ImporterDepuisExcel([FromBody] List<AddMultipleReferencesDto> produits)
        {
            if (produits == null || !produits.Any())
                return BadRequest("Liste vide.");

            Console.WriteLine($"🎯 DÉBUT IMPORT - Reçu {produits.Count} produits");

            // Log détaillé de chaque produit reçu
            for (int i = 0; i < produits.Count; i++)
            {
                var p = produits[i];
                Console.WriteLine($"📋 Produit {i + 1}/{produits.Count}: '{p.ReferanceCartes}' avec {p.References.Count} références");
            }

            try
            {
                await _service.AjouterPlusieursProduitsAsync(produits);

                Console.WriteLine($"✅ IMPORT TERMINÉ - {produits.Count} produits traités");

                return Ok(new
                {
                    message = "✅ Produits importés avec succès.",
                    totalProduits = produits.Count,
                    totalReferences = produits.Sum(p => p.References.Count)
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ ERREUR IMPORT: {ex.Message}");
                Console.WriteLine($"❌ STACK TRACE: {ex.StackTrace}");
                return StatusCode(500, $"Erreur lors de l'importation: {ex.Message}");
            }
        }

        //ad liste des referance a une carte existante
        [HttpPost("{referanceCartes}/addmultiple")]
        public async Task<IActionResult> AjouterPlusieursReferences(string referanceCartes, [FromBody] List<ReferenceDto> dtos)
        {
            await _service.AjouterReferencesAsync(referanceCartes, dtos);
            return Ok(new { message = $"✅ {dtos.Count} références ajoutées à {referanceCartes}" });
        }

        [HttpDelete("{referanceCartes}/supprimer-reference")]
        //bch nfasa5 ref et part number ml refCarte
        public async Task<IActionResult> SupprimerReference(
       string referanceCartes,
       [FromQuery] string? refName,
       [FromQuery] string? partNumber)
        {
               await _service.SupprimerReferenceAsync(referanceCartes, refName, partNumber);
                return Ok(new { message = "✅ Référence supprimée avec succès." });
        }

        [HttpDelete("supprimerCarte/{referanceCartes}")]
        public async Task<IActionResult> SupprimerCarte(string referanceCartes)
        {
            var success = await _service.SupprimerCarteAsync(referanceCartes);
            if (success)
                return Ok(new { message = "✅ Carte supprimée avec succès." });
            return BadRequest(new { erreur = "❌ Erreur lors de la suppression." });
        }


        [HttpPut("update/{id}")]
        public async Task<IActionResult> MettreAJour(int id, [FromBody] AddProduitDto dto)
        {
            await _service.MettreAJourAsync(id, dto);
            return Ok(new { message = "🔄 Produit mis à jour." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Supprimer(int id)
        {
            await _service.SupprimerAsync(id);
            return Ok(new { message = "🗑️ Produit supprimé." });
        }
    }
}
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Proto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System;

namespace Examen.WEB.Pages.Proto
{
    public class AddProtoModel : PageModel
    {
        private readonly IProtoService _protoService;

        public AddProtoModel(IProtoService protoService)
        {
            _protoService = protoService;
        }

        [BindProperty]
        public AddProtoDto? Proto { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet()
        {
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Error = "Formulaire invalide.";
                return Page();
            }

            try
            {
                var existing = _protoService.ObtenirProtoParRef(Proto.RefProduit);
                if (existing != null)
                {
                    Error = "Cette référence de prototype existe déjà.";
                    return Page();
                }

                _protoService.AjouterProto(Proto);
                Message = "Prototype ajouté avec succès.";
               // ModelState.Clear();

                TempData["Message"] = $"✅ Prototype {Proto.RefProduit} ajouté avec succès.";
                //  return RedirectToPage("/FrontOffice/FrontOffice");
                return RedirectToPage("/Proto/ValidationProto", new { refProduit = Proto.RefProduit });

            }
            catch (Exception ex)
            {
                Error = ex.Message;
            }

            return Page();
        }
    }
}
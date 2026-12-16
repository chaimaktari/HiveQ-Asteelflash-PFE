using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.Record.Derogation;
//using Asteel.ApplicationCore.Record.DtoDerogation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Examen.WEB.Pages.Production
{
    public class DerogationsModel : PageModel
    {
        private readonly IDerogationService _derogationService;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly IWebHostEnvironment _env;

        public DerogationsModel(IDerogationService derogationService, IHttpContextAccessor httpContextAccessor, IWebHostEnvironment env)
        {
            _derogationService = derogationService;
            _httpContextAccessor = httpContextAccessor;
            _env = env;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty(SupportsGet = true)]
        public string Etape { get; set; } = string.Empty;

        [BindProperty]
        public AddDerogationDto Form { get; set; } = new();

        [BindProperty]
        public IFormFile? DerogationFichier { get; set; }

        public bool ShowPopup { get; set; } = false;

        public void OnGet(string? refProduit, string? etape)
        {
            RefProduit = refProduit ?? string.Empty;
            Etape = etape ?? string.Empty;

            Form.RefProduit = RefProduit;
            Form.Etape = Etape;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userMatricule = int.Parse(User.FindFirst("matricule")?.Value ?? "0");
            if (userMatricule == 0)
                return Unauthorized();

            if (DerogationFichier != null)
            {
                var fileName = $"{Guid.NewGuid()}_{DerogationFichier.FileName}";
                var filePath = Path.Combine(_env.WebRootPath, "uploads", fileName);

                using var stream = new FileStream(filePath, FileMode.Create);
                await DerogationFichier.CopyToAsync(stream);

                Form.DerogationFichierPath = $"/uploads/{fileName}";
            }

            var success = await _derogationService.AjouterDerogationAsync(userMatricule, Form);
            if (success)
            {
                ShowPopup = true;
            }

            return Page();
        }
    }
}

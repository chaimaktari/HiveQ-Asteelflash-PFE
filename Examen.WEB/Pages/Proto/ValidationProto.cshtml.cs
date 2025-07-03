using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;


namespace Examen.WEB.Pages.Proto
{
    [Authorize(Roles = "ADMIN,ING_QUALITE")]
    public class ValidationProtoModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public ValidationProtoModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty(SupportsGet = true)]
        public string RefProduit { get; set; } = string.Empty;

        [BindProperty]
        public string? Commentaire { get; set; }

        [BindProperty]
        public bool Reunion { get; set; }

      
        public int DerogationReference { get; set; }

        public string? DerogationSujet { get; set; }

       
        public IFormFile? FichierPdf { get; set; }

        [BindProperty]
        public IFormFile? fichierPLM { get; set; }

        [BindProperty]
        public IFormFile? fichierPRG { get; set; }

        public string? Message { get; set; }
        public string? ErreurMessage { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(RefProduit) || fichierPLM == null || fichierPRG == null)
            {
                ErreurMessage = "❌ Tous les fichiers (PLM, PRG) sont requis.";
                return Page();
            }

            if (!Reunion && string.IsNullOrWhiteSpace(Commentaire))
            {
                ErreurMessage = "❌ Merci d'ajouter un commentaire si la réunion J-1 n'a pas été faite.";
                return Page();
            }

            bool derogationActivee = Request.Form["toggleDerogation"] == "on";

            // Si dérogation activée mais champs manquants
            if (derogationActivee && (DerogationReference == 0 || string.IsNullOrWhiteSpace(DerogationSujet) || FichierPdf == null))
            {
                ErreurMessage = "❌ Tous les champs de dérogation sont requis si elle est activée.";
                return Page();
            }

            try
            {
                var client = _clientFactory.CreateClient("WithCookies");

                using var content = new MultipartFormDataContent
        {
            { new StringContent(Reunion.ToString()), "Reunion" },
            { new StringContent(Commentaire ?? ""), "Commentaire" },
            { new StringContent(derogationActivee ? DerogationReference.ToString() : "0"), "DerogationReference" },
            { new StringContent(derogationActivee ? DerogationSujet ?? "" : ""), "DerogationSujet" }
        };

                using var streamPLM = fichierPLM.OpenReadStream();
                content.Add(new StreamContent(streamPLM)
                {
                    Headers = { ContentType = new MediaTypeHeaderValue(fichierPLM.ContentType) }
                }, "fichierPLM", fichierPLM.FileName);

                using var streamPRG = fichierPRG.OpenReadStream();
                content.Add(new StreamContent(streamPRG)
                {
                    Headers = { ContentType = new MediaTypeHeaderValue(fichierPRG.ContentType) }
                }, "fichierPRG", fichierPRG.FileName);

                if (derogationActivee && FichierPdf != null)
                {
                    using var streamPDF = FichierPdf.OpenReadStream();
                    content.Add(new StreamContent(streamPDF)
                    {
                        Headers = { ContentType = new MediaTypeHeaderValue(FichierPdf.ContentType) }
                    }, "FichierPdf", FichierPdf.FileName);
                }

                var endpoint = $"https://localhost:7176/a/protos/{RefProduit.Trim()}/validerProto";
                var response = await client.PutAsync(endpoint, content);

                if (response.Content.Headers.ContentType?.MediaType == "application/json")
                {
                    var json = await response.Content.ReadFromJsonAsync<ApiMessage>();
                    if (response.IsSuccessStatusCode)
                        Message = json?.Message;
                    else
                        ErreurMessage = json?.Message;
                }
                else
                {
                    var result = await response.Content.ReadAsStringAsync();
                    if (response.IsSuccessStatusCode)
                        Message = result;
                    else
                        ErreurMessage = result;
                }
            }
            catch (HttpRequestException ex)
            {
                ErreurMessage = $"❌ Erreur réseau : {ex.Message}";
            }
            catch (Exception ex)
            {
                ErreurMessage = $"❌ Erreur inattendue : {ex.Message}";
            }

            return Page();
        }


        public class ApiMessage
        {
            public string? Message { get; set; }
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Authorization;
using System.Net.Http.Headers;
using System.Net;
using System.Text.RegularExpressions;

namespace Examen.WEB.Pages.Proto
{
    [Authorize]
    public class ValidationProtoModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;
        private readonly ILogger<ValidationProtoModel> _logger;

        public ValidationProtoModel(IHttpClientFactory clientFactory, ILogger<ValidationProtoModel> logger)
        {
            _clientFactory = clientFactory;
            _logger = logger;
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
            if (!ValidateInputs())
                return Page();

            try
            {
                using var client = await CreateAuthenticatedClient();
                using var content = CreateMultipartFormData();

                var endpoint = $"https://localhost:7176/a/protos/{RefProduit.Trim()}/validerProto";
                _logger.LogInformation("Envoi de la requête à {Endpoint}", endpoint);

                var response = await client.PutAsync(endpoint, content);
                var body = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Erreur renvoyée par l'API : {Body}", body);

                    // Nettoyage du message d'erreur
                    ErreurMessage = CleanErrorMessage(body);
                    return Page();
                }

                // ✅ Cas succès : tu peux afficher un message de confirmation ici
                Message = "Le prototype a été validé avec succès.";
                return Page();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Erreur réseau lors de la validation du prototype");
                ErreurMessage = $"Erreur réseau : {ex.Message}";
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur inattendue lors de la validation du prototype");
                ErreurMessage = $"Erreur inattendue : {ex.Message}";
                return Page();
            }
        }

        private string CleanErrorMessage(string rawMessage)
        {
            // 1. Supprimer codes Unicode, emojis et caractères spéciaux
            string unicodePattern = @"\\u[0-9A-Fa-f]{4}";
            var cleanedMessage = Regex.Replace(rawMessage, unicodePattern, "")
                .Replace("❌", "")
                .Replace("➡", "-")
                .Replace("\\r\\n", "\n")
                .Replace("\\n", "\n")
                .Replace("\r\n", "\n")
                .Replace("\r", "\n")
                .Replace("\n\n", "\n") // évite les doublons
                .Replace("\"", "")
                .Trim();

            // 2. Supprimer doublons
            cleanedMessage = Regex.Replace(cleanedMessage, @"Validation échouée\s*:\s*Validation échouée\s*:", "Validation échouée :");

            // 3. Ajoute saut de ligne entre les sections ("Les XYZ :")
            cleanedMessage = Regex.Replace(cleanedMessage, @"(Les .+?:)", "\n$1");

            // 4. Ajoute un saut de ligne final s’il manque
            if (!cleanedMessage.EndsWith("\n"))
                cleanedMessage += "\n";

            return $"❌ {cleanedMessage}";
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(RefProduit) || fichierPLM == null || fichierPRG == null)
            {
                ErreurMessage = "❌ Tous les fichiers (PLM, PRG) sont requis.";
                return false;
            }

            if (!Reunion && string.IsNullOrWhiteSpace(Commentaire))
            {
                ErreurMessage = "❌ Merci d'ajouter un commentaire si la réunion J-1 n'a pas été faite.";
                return false;
            }

            bool derogationActivee = Request.Form["toggleDerogation"] == "on";
            if (derogationActivee && (DerogationReference == 0 || string.IsNullOrWhiteSpace(DerogationSujet) || FichierPdf == null))
            {
                ErreurMessage = "❌ Tous les champs de dérogation sont requis si elle est activée.";
                return false;
            }

            return true;
        }

        private async Task<HttpClient> CreateAuthenticatedClient()
        {
            // Ne plus utiliser _clientFactory car on veut gérer nous même les cookies
            var handler = new HttpClientHandler
            {
                UseCookies = true,
                CookieContainer = new CookieContainer(),
                ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
            };

            var uri = new Uri("https://localhost:7176");

            // Copie des cookies d'authentification depuis la requête HTTP actuelle
            foreach (var cookie in Request.Cookies)
            {
                _logger.LogInformation("Ajout du cookie {Key}", cookie.Key);
                handler.CookieContainer.Add(uri, new Cookie(cookie.Key, cookie.Value));
            }


            return new HttpClient(handler)
            {
                BaseAddress = uri,
                DefaultRequestHeaders = { Accept = { new MediaTypeWithQualityHeaderValue("application/json") } }
            };
        }

        private MultipartFormDataContent CreateMultipartFormData()
        {
            bool derogationActivee = Request.Form["toggleDerogation"] == "on";
            var content = new MultipartFormDataContent
            {
                { new StringContent(Reunion.ToString()), "Reunion" },
                { new StringContent(Commentaire ?? ""), "Commentaire" },
                { new StringContent(derogationActivee ? DerogationReference.ToString() : "0"), "DerogationReference" },
                { new StringContent(derogationActivee ? DerogationSujet ?? "" : ""), "DerogationSujet" }
            };

            AddFileContent(content, fichierPLM!, "fichierPLM");
            AddFileContent(content, fichierPRG!, "fichierPRG");

            if (derogationActivee && FichierPdf != null)
            {
                AddFileContent(content, FichierPdf, "FichierPdf");
            }

            return content;
        }

        private void AddFileContent(MultipartFormDataContent content, IFormFile file, string name)
        {
            var fileContent = new StreamContent(file.OpenReadStream())
            {
                Headers = { ContentType = new MediaTypeHeaderValue(file.ContentType) }
            };
            content.Add(fileContent, name, file.FileName);
        }

        private async Task ProcessResponse(HttpResponseMessage response)
        {
            _logger.LogInformation("Réponse reçue : {StatusCode}", response.StatusCode);

            if (response.Content.Headers.ContentType?.MediaType == "application/json")
            {
                var json = await response.Content.ReadFromJsonAsync<ApiMessage>();
                if (response.IsSuccessStatusCode)
                {
                    Message = json?.Message;
                    _logger.LogInformation("Succès : {Message}", Message);
                }
                else
                {
                    ErreurMessage = json?.Message ?? $"Erreur {response.StatusCode}";
                    _logger.LogError("Erreur API : {ErrorMessage}", ErreurMessage);
                }
            }
            else
            {
                var result = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    Message = result;
                    _logger.LogInformation("Succès : {Message}", Message);
                }
                else
                {
                    ErreurMessage = result;
                    _logger.LogError("Erreur API : {ErrorMessage}", ErreurMessage);
                }
            }
        }

        public class ApiMessage
        {
            public string? Message { get; set; }
        }
    }
}

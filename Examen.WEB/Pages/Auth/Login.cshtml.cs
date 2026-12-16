using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Asteel.ApplicationCore.Record.AuthentificationRecord;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;
using System.Net;

namespace Examen.WEB.Pages.Auth
{
    public class LoginModel : PageModel
    {
        private readonly IHttpClientFactory _clientFactory;

        public LoginModel(IHttpClientFactory clientFactory)
        {
            _clientFactory = clientFactory;
        }

        [BindProperty]
        public SignInDto LoginData { get; set; }

        public string Message { get; set; }
        public string Error { get; set; }

        public void OnGet()
        {
            // Vérifier si l'utilisateur est déjà connecté
            if (User.Identity.IsAuthenticated)
            {
                Console.WriteLine($"✅ Utilisateur déjà connecté: {User.Identity.Name}");
                Response.Redirect("/FrontOffice/Test");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                Error = "Veuillez remplir tous les champs correctement.";
                return Page();
            }

            Console.WriteLine($"\n🔐 ===== DÉBUT CONNEXION =====");
            Console.WriteLine($"📍 Tentative de connexion pour matricule: {LoginData.Matricule}");

            try
            {
                // ✅ DEBUG: Afficher les cookies existants
                Console.WriteLine("🔍 COOKIES EXISTANTS DANS LE NAVIGATEUR:");
                foreach (var cookie in Request.Cookies)
                {
                    var value = cookie.Value.Length > 20 ? cookie.Value[..20] + "..." : cookie.Value;
                    Console.WriteLine($"   {cookie.Key} = {value}");
                }

                // ✅ CONFIGURATION HTTPCLIENT AVEC GESTION MANUELLE DES COOKIES
                var handler = new HttpClientHandler()
                {
                    UseCookies = true,
                    CookieContainer = new CookieContainer()
                };

                using var client = new HttpClient(handler);
                client.BaseAddress = new Uri("https://localhost:7176/");
                client.DefaultRequestHeaders.Add("Accept", "application/json");

                Console.WriteLine($"🌐 URL de base du client: {client.BaseAddress}");

                // ✅ COPIER LES COOKIES EXISTANTS DU NAVIGATEUR VERS HTTPCLIENT
                CopyBrowserCookiesToHttpClient(handler.CookieContainer, client.BaseAddress);

                // ✅ APPEL À L'API DE CONNEXION
                Console.WriteLine("📞 Appel à l'API de connexion...");
                var response = await client.PostAsJsonAsync("api/auth/signin", LoginData);
                var responseContent = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"📈 Status de réponse: {response.StatusCode}");
                Console.WriteLine($"📄 Contenu de réponse: {responseContent}");

                // ✅ DEBUG: Afficher les cookies reçus de l'API
                Console.WriteLine("🍪 COOKIES REÇUS DE L'API:");
                foreach (Cookie cookie in handler.CookieContainer.GetCookies(client.BaseAddress))
                {
                    var value = cookie.Value.Length > 20 ? cookie.Value[..20] + "..." : cookie.Value;
                    Console.WriteLine($"   {cookie.Name} = {value} (Expires: {cookie.Expires})");
                }

                if (response.IsSuccessStatusCode)
                {
                    Console.WriteLine("✅ Réponse API réussie, traitement des données...");

                    var result = await response.Content.ReadFromJsonAsync<UserInfoResponseDTO>();
                    if (result == null)
                    {
                        Console.WriteLine("❌ Impossible de désérialiser la réponse");
                        Error = "⚠️ Erreur lors du traitement de la réponse du serveur.";
                        return Page();
                    }

                    Console.WriteLine($"👤 Utilisateur connecté: {result.Email} - Rôle: {result.Role}");

                    // ✅ COPIER LES COOKIES JWT DE L'API VERS LE NAVIGATEUR
                    CopyApiCookiesToBrowser(handler.CookieContainer, client.BaseAddress);

                    // ✅ CRÉER LA SESSION COOKIE POUR LES PAGES RAZOR
                    await CreateRazorSession(result);

                    Console.WriteLine("✅ Session complète créée avec succès");
                    Message = $"Connexion réussie ! Bienvenue {result.Prenom} {result.Nom}";

                    // ✅ TEST: Vérifier que les cookies sont bien créés
                    await TestCookieCreation();

                    return RedirectToPage("/FrontOffice/Test");
                }
                else
                {
                    Console.WriteLine($"❌ Échec de la connexion API: {response.StatusCode}");
                    Console.WriteLine($"📄 Détail de l'erreur: {responseContent}");

                    try
                    {
                        var errorResult = await response.Content.ReadFromJsonAsync<ApiError>();
                        Error = errorResult?.Message ?? $"Erreur {response.StatusCode}: Connexion refusée";
                    }
                    catch
                    {
                        Error = response.StatusCode == HttpStatusCode.Unauthorized
                            ? "Matricule ou mot de passe incorrect"
                            : $"Erreur serveur ({response.StatusCode})";
                    }
                }
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"❌ Erreur de réseau: {ex.Message}");
                Error = "Impossible de contacter le serveur. Vérifiez que l'API est démarrée.";
            }
            catch (TaskCanceledException ex)
            {
                Console.WriteLine($"❌ Timeout de la requête: {ex.Message}");
                Error = "La requête a pris trop de temps. Veuillez réessayer.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur inattendue: {ex.Message}");
                Console.WriteLine($"📍 Stack trace: {ex.StackTrace}");
                Error = $"Erreur inattendue: {ex.Message}";
            }

            Console.WriteLine($"===== FIN CONNEXION =====\n");
            return Page();
        }

        // ✅ MÉTHODE POUR COPIER LES COOKIES DU NAVIGATEUR VERS HTTPCLIENT
        private void CopyBrowserCookiesToHttpClient(CookieContainer container, Uri baseUri)
        {
            try
            {
                Console.WriteLine("🔄 Copie des cookies du navigateur vers HttpClient...");
                int cookiesCopied = 0;

                foreach (var browserCookie in Request.Cookies)
                {
                    if (browserCookie.Key == "AccessToken" || browserCookie.Key == "RefreshToken")
                    {
                        var cookie = new Cookie(browserCookie.Key, browserCookie.Value, "/", baseUri.Host);
                        container.Add(cookie);
                        Console.WriteLine($"   ✅ {browserCookie.Key} copié vers HttpClient");
                        cookiesCopied++;
                    }
                }

                Console.WriteLine($"📊 Total cookies copiés vers HttpClient: {cookiesCopied}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur lors de la copie des cookies vers HttpClient: {ex.Message}");
            }
        }

        // ✅ MÉTHODE POUR COPIER LES COOKIES DE L'API VERS LE NAVIGATEUR
        private void CopyApiCookiesToBrowser(CookieContainer container, Uri baseUri)
        {
            try
            {
                Console.WriteLine("🔄 Copie des cookies de l'API vers le navigateur...");
                int cookiesCopied = 0;

                foreach (Cookie apiCookie in container.GetCookies(baseUri))
                {
                    if (apiCookie.Name == "AccessToken" || apiCookie.Name == "RefreshToken")
                    {
                        var cookieOptions = new CookieOptions
                        {
                            HttpOnly = true,
                            Secure = false, // false en développement, true en production
                            SameSite = SameSiteMode.Lax,
                            Path = "/",
                            Expires = apiCookie.Expires != DateTime.MinValue
                                ? apiCookie.Expires
                                : (apiCookie.Name == "AccessToken"
                                    ? DateTimeOffset.UtcNow.AddHours(1)
                                    : DateTimeOffset.UtcNow.AddDays(7))
                        };

                        Response.Cookies.Append(apiCookie.Name, apiCookie.Value, cookieOptions);

                        var valuePreview = apiCookie.Value.Length > 15 ? apiCookie.Value[..15] + "..." : apiCookie.Value;
                        Console.WriteLine($"   ✅ {apiCookie.Name} copié vers navigateur: {valuePreview}");
                        cookiesCopied++;
                    }
                }

                Console.WriteLine($"📊 Total cookies copiés vers navigateur: {cookiesCopied}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur lors de la copie des cookies vers le navigateur: {ex.Message}");
            }
        }

        // ✅ MÉTHODE POUR CRÉER LA SESSION RAZOR
        private async Task CreateRazorSession(UserInfoResponseDTO userInfo)
        {
            try
            {
                Console.WriteLine("🔐 Création de la session Cookie pour les pages Razor...");

                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.NameIdentifier, userInfo.Matricule.ToString()),
                    new Claim(ClaimTypes.Email, userInfo.Email),
                    new Claim(ClaimTypes.Name, $"{userInfo.Prenom} {userInfo.Nom}"),
                    new Claim("Nom", userInfo.Nom),
                    new Claim("Prenom", userInfo.Prenom),
                    new Claim(ClaimTypes.Role, userInfo.Role),
                    new Claim("Matricule", userInfo.Matricule.ToString())
                };

                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var principal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = true, // Cookie persistant
                    ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8), // Expire dans 8 heures
                    AllowRefresh = true
                };

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);

                Console.WriteLine($"   ✅ Session créée pour: {userInfo.Email}");
                Console.WriteLine($"   🏷️ Rôle: {userInfo.Role}");
                Console.WriteLine($"   ⏰ Expire dans: 8 heures");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lors de la création de la session Razor: {ex.Message}");
                throw;
            }
        }

        // ✅ MÉTHODE DE TEST POUR VÉRIFIER LA CRÉATION DES COOKIES
        private async Task TestCookieCreation()
        {
            try
            {
                Console.WriteLine("🧪 Test de vérification des cookies créés...");

                // Vérifier les cookies dans la réponse
                var accessTokenExists = Request.Cookies.ContainsKey("AccessToken");
                var refreshTokenExists = Request.Cookies.ContainsKey("RefreshToken");
                var sessionExists = User.Identity.IsAuthenticated;

                Console.WriteLine($"   🍪 AccessToken dans les cookies: {accessTokenExists}");
                Console.WriteLine($"   🍪 RefreshToken dans les cookies: {refreshTokenExists}");
                Console.WriteLine($"   👤 Session utilisateur active: {sessionExists}");

                if (sessionExists)
                {
                    Console.WriteLine($"   📋 Nom utilisateur: {User.Identity.Name}");
                    Console.WriteLine($"   🎭 Rôles: {string.Join(", ", User.Claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value))}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Erreur lors du test des cookies: {ex.Message}");
            }
        }

        // ✅ ACTION POUR LA DÉCONNEXION
        public async Task<IActionResult> OnPostLogoutAsync()
        {
            try
            {
                Console.WriteLine("🚪 Début de la déconnexion...");

                // Appeler l'API de déconnexion si possible
                try
                {
                    var handler = new HttpClientHandler() { UseCookies = true, CookieContainer = new CookieContainer() };
                    using var client = new HttpClient(handler);
                    client.BaseAddress = new Uri("https://localhost:7176/");

                    // Copier les cookies pour l'appel de déconnexion
                    CopyBrowserCookiesToHttpClient(handler.CookieContainer, client.BaseAddress);

                    var response = await client.PostAsync("api/Auth/logout", null);
                    Console.WriteLine($"📞 Appel API logout: {response.StatusCode}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"⚠️ Erreur lors de l'appel API logout: {ex.Message}");
                }

                // Déconnecter la session Cookie Razor
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                // Supprimer tous les cookies d'authentification
                Response.Cookies.Delete("AccessToken", new CookieOptions { Path = "/" });
                Response.Cookies.Delete("RefreshToken", new CookieOptions { Path = "/" });
                Response.Cookies.Delete("AsteelFlashSession", new CookieOptions { Path = "/" });

                Console.WriteLine("✅ Déconnexion complète réussie");
                Message = "Vous avez été déconnecté avec succès.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur lors de la déconnexion: {ex.Message}");
                Error = "Erreur lors de la déconnexion: " + ex.Message;
            }

            return RedirectToPage("/Auth/Login");
        }

        // ✅ ACTION DE TEST POUR VÉRIFIER L'ÉTAT DES COOKIES
        public async Task<IActionResult> OnPostTestCookiesAsync()
        {
            Console.WriteLine("\n🧪 ===== TEST DES COOKIES =====");

            try
            {
                var handler = new HttpClientHandler() { UseCookies = true, CookieContainer = new CookieContainer() };
                using var client = new HttpClient(handler);
                client.BaseAddress = new Uri("https://localhost:7176/");

                CopyBrowserCookiesToHttpClient(handler.CookieContainer, client.BaseAddress);

                var response = await client.GetAsync("api/auth/debug-cookies");
                var content = await response.Content.ReadAsStringAsync();

                Console.WriteLine($"📞 Test API: {response.StatusCode}");
                Console.WriteLine($"📄 Réponse: {content}");

                Message = $"Test terminé. Status: {response.StatusCode}. Voir la console pour les détails.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Erreur test: {ex.Message}");
                Error = "Erreur lors du test: " + ex.Message;
            }

            Console.WriteLine("=============================\n");
            return Page();
        }

        // ✅ DTO POUR LES ERREURS API
        public class ApiError
        {
            public string Message { get; set; }
        }
    }
}
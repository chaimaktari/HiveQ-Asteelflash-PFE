
using System.Net;
using Microsoft.AspNetCore.Http;


namespace Asteel.ApplicationCore.Services.ServiceAuthentication
{


    public class TokenRefreshHandler : DelegatingHandler
    {
        private readonly IHttpContextAccessor _contextAccessor;

        public TokenRefreshHandler(IHttpContextAccessor contextAccessor)
        {
            _contextAccessor = contextAccessor;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // 🔄 Exécute la requête initiale
            var response = await base.SendAsync(request, cancellationToken);

            if (response.StatusCode == HttpStatusCode.Unauthorized)
            {
                var context = _contextAccessor.HttpContext;
                if (context == null)
                    return response;

                var refreshClient = new HttpClient();
                refreshClient.BaseAddress = new Uri($"{context.Request.Scheme}://{context.Request.Host}");

                var refreshRequest = new HttpRequestMessage(HttpMethod.Post, "/api/auth/refresh");
                refreshRequest.Headers.Add("X-Requested-With", "XMLHttpRequest");

                // ✅ On passe les cookies du client (dont RefreshToken)
                if (context.Request.Headers.TryGetValue("Cookie", out var cookieHeader))
                {
                    refreshRequest.Headers.Add("Cookie", cookieHeader.ToString());
                }

                var refreshResponse = await refreshClient.SendAsync(refreshRequest, cancellationToken);

                if (refreshResponse.IsSuccessStatusCode)
                {
                    // 🔁 Rejoue la requête initiale avec les mêmes paramètres
                    var newRequest = CloneRequest(request);
                    return await base.SendAsync(newRequest, cancellationToken);
                }
            }

            return response;
        }

        private static HttpRequestMessage CloneRequest(HttpRequestMessage oldRequest)
        {
            var newRequest = new HttpRequestMessage(oldRequest.Method, oldRequest.RequestUri)
            {
                Content = oldRequest.Content
            };

            foreach (var header in oldRequest.Headers)
                newRequest.Headers.TryAddWithoutValidation(header.Key, header.Value);

            return newRequest;
        }
    }

}
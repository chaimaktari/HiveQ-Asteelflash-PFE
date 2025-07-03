using Asteel.ApplicationCore.Interfaces.IProto;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;


namespace Asteel.ApplicationCore.Services.ProtoService
{

    public class PdcaReminderService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;

        public PdcaReminderService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var maintenant = DateTime.Now;

                    // Exemple : tous les jours à 00:31
                    if (maintenant.Hour == 12 && maintenant.Minute == 0)
                    {
                        using (var scope = _serviceProvider.CreateScope())
                        {
                            var pdcaService = scope.ServiceProvider.GetRequiredService<IPdcaService>();
                            await pdcaService.EnvoyerAlertesPdcasAsync();
                        }

                        // On attend 61 secondes pour éviter une double exécution pendant la même minute
                        await Task.Delay(TimeSpan.FromSeconds(61), stoppingToken);
                    }
                    else
                    {
                        // Vérifie l’heure toutes les 30 secondes
                        await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
                    }
                }
                catch (TaskCanceledException)
                {
                    // Annulation normale → on sort de la boucle
                    break;
                }
                catch (Exception ex)
                {
                    // Log l’erreur sans arrêter le service
                    Console.WriteLine($"❌ Erreur dans PdcaReminderService : {ex.Message}");
                    // Petite pause avant de reprendre pour éviter la boucle infinie rapide
                    await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
                }
            }
        }

    }
}

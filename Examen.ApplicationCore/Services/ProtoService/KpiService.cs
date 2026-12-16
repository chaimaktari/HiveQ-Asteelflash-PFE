using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class KpiService : IKpiService
    {
        private readonly IKpiRepository _repository;

        public KpiService(IKpiRepository repository)
        {
            _repository = repository;
        }

        public async Task AjouterKpiAsync(KPI kpi)
        {
            await _repository.AjouterKpiAsync(kpi);
        }

        public async Task<KPI> AjouterKpiDepuisFichierAsync(string cheminFichier, int userMatricule, string refProduit)
        {
          string pythonExe = "python";
          string scriptPath = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", "Examen.ApplicationCore", "PythonScripts", "kpi_extractor.py"));
            ;

            if (!File.Exists(scriptPath))
                throw new FileNotFoundException("❌ Script Python introuvable.", scriptPath);

            if (!File.Exists(cheminFichier))
                throw new FileNotFoundException("❌ Fichier Excel introuvable.", cheminFichier);

            var startInfo = new ProcessStartInfo
            {
                FileName = pythonExe,
                Arguments = $"\"{scriptPath}\" \"{cheminFichier}\"",
                WorkingDirectory = Path.GetDirectoryName(scriptPath)!,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };

            using var process = new Process { StartInfo = startInfo };
            process.Start();

            string output = await process.StandardOutput.ReadToEndAsync();
            string error = await process.StandardError.ReadToEndAsync();
            process.WaitForExit();

            if (process.ExitCode != 0)
                throw new Exception($"❌ Erreur Python : {error}");

            var dictionnaire = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(output);

            if (dictionnaire == null || dictionnaire.Count == 0)
                throw new Exception("❌ Résultat vide ou illisible.");

            var kpi = new KPI
            {
                RefProduit = refProduit,
                DateMesure = DateTime.Now,
                UserMatricule = userMatricule,
                CartesProduites = ExtraireEntierParMotCle(dictionnaire, "Nombre de cartes produites"),
                CartesControlees = ExtraireEntierParMotCle(dictionnaire, "Nombre de cartes controlees"),
                CartesEnDefaut = ExtraireEntierParMotCle(dictionnaire, "Nombre de cartes en defaut"),
                PpmComposant = ExtraireEntierParMotCle(dictionnaire, "ppm composant"),
                Ppm = ExtraireEntierParMotCleExact(dictionnaire, "ppm"),
                Fpy = ExtraireDoubleParMotCle(dictionnaire, "FPY"),
                Yield = ExtraireDoubleParMotCle(dictionnaire, "Yield")
            };

            await _repository.AjouterKpiAsync(kpi);
            return kpi;
        }

        public async Task<List<KPI>> GetAllKpiAsync()
        {
            return await _repository.GetAllKpiAsync();
        }

        private int ExtraireEntierParMotCle(Dictionary<string, JsonElement> dict, string motCle)
        {
            foreach (var kvp in dict)
            {
                if (kvp.Key.Contains(motCle, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (kvp.Value.TryGetInt32(out int val)) return val;
                    if (kvp.Value.TryGetDouble(out double dbl)) return (int)dbl;
                }
            }
            return 0;
        }

        private int ExtraireEntierParMotCleExact(Dictionary<string, JsonElement> dict, string motCleExact)
        {
            // Pour éviter "ppm composant" quand on cherche "ppm"
            if (dict.TryGetValue(motCleExact, out var valeur) && valeur.ValueKind == JsonValueKind.Number)
            {
                if (valeur.TryGetInt32(out int val)) return val;
                if (valeur.TryGetDouble(out double dbl)) return (int)dbl;
            }
            return 0;
        }

        private double ExtraireDoubleParMotCle(Dictionary<string, JsonElement> dict, string motCle)
        {
            foreach (var kvp in dict)
            {
                if (kvp.Key.Contains(motCle, StringComparison.InvariantCultureIgnoreCase))
                {
                    if (kvp.Value.TryGetDouble(out double val)) return val;
                }
            }
            return 0.0;
        }
    }
}

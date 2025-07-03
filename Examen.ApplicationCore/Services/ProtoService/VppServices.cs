using ExcelDataReader;
using System.Data;
using Asteel.ApplicationCore.Domain.Entite;
using Asteel.ApplicationCore.Interfaces.IProto;
using Asteel.ApplicationCore.IRepository;
using Asteel.ApplicationCore.Record.Proto;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace Asteel.ApplicationCore.Services.ProtoService
{
    public class VppService : IVppService
    {
        private readonly IVppRepository _repo;

        public VppService(IVppRepository repo)
        {
            _repo = repo;
        }

        private string GetCheminPlm(string refProduit)
        {
            string dossier = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads", refProduit);
            return Path.Combine(dossier, $"PLM_{refProduit}.xlsx");
        }

        public (string Number, string Description)? ObtenirInfosParPartNumber(string refProduit, string partNumber)
        {
            string chemin = GetCheminPlm(refProduit);
            if (!File.Exists(chemin)) return null;

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                using var stream = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = ExcelReaderFactory.CreateReader(stream);
                var result = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                });

                var table = result.Tables[0];
                string colLevel = null, colNumber = null, colDescription = null;

                foreach (DataColumn col in table.Columns)
                {
                    var name = col.ColumnName.Trim().ToLower();
                    if (name.Contains("level")) colLevel = col.ColumnName;
                    else if (name == "number") colNumber = col.ColumnName;
                    else if (name.Contains("description")) colDescription = col.ColumnName;
                }

                if (colLevel == null || colNumber == null || colDescription == null)
                    return null;

                foreach (DataRow row in table.Rows)
                {
                    var level = row[colLevel]?.ToString()?.Trim();
                    var number = row[colNumber]?.ToString()?.Trim()?.ToUpper();

                    if (level == "0" || string.IsNullOrWhiteSpace(number)) continue;

                    if (number == partNumber.Trim().ToUpper())
                    {
                        var description = row[colDescription]?.ToString()?.Trim() ?? "";
                        return (number, description);
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        public async Task<(bool success, bool complet)> EstComplet(string refProduit)
        {
            string chemin = GetCheminPlm(refProduit);
            if (!File.Exists(chemin)) return (false, false);

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                using var stream = new FileStream(chemin, FileMode.Open, FileAccess.Read);
                using var reader = ExcelReaderFactory.CreateReader(stream);

                var dataset = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                });

                var table = dataset.Tables[0];
                var partNumbersPlm = new HashSet<string>();

                var colNumber = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "number")?.ColumnName;
                var colLevel = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower().Contains("level"))?.ColumnName;

                if (colNumber == null || colLevel == null) return (false, false);

                foreach (DataRow row in table.Rows)
                {
                    if (row[colLevel]?.ToString()?.Trim() == "0") continue;

                    var number = row[colNumber]?.ToString()?.Trim()?.ToUpper();
                    if (!string.IsNullOrWhiteSpace(number))
                        partNumbersPlm.Add(number);
                }

                var partNumbersVpp = await _repo.GetCodesByRefProduitAsync(refProduit);
                var partNumbersVppSet = partNumbersVpp.Select(x => x.Trim().ToUpper()).ToHashSet();

                bool complet = partNumbersPlm.SetEquals(partNumbersVppSet);
                return (true, complet);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erreur dans EstComplet: " + ex.Message);
                return (false, false);
            }
        }

       

        public ResultatValidation? ValiderEtExtraireDepuisPlm(string refProduit, string partNumber)
        {
            string chemin = GetCheminPlm(refProduit);
            if (!File.Exists(chemin)) return null;

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                using var stream = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = ExcelReaderFactory.CreateReader(stream);
                var result = reader.AsDataSet(new ExcelDataSetConfiguration
                {
                    ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
                });

                var table = result.Tables[0];

                var colLevel = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "level")?.ColumnName;
                var colNumber = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "number")?.ColumnName;
                var colDescription = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower().Contains("description"))?.ColumnName;
                var colTest = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "test")?.ColumnName;

                if (colLevel == null || colNumber == null || colDescription == null)
                    return null;

                foreach (DataRow row in table.Rows)
                {
                    var level = row[colLevel]?.ToString()?.Trim();
                    var number = row[colNumber]?.ToString()?.Trim()?.ToUpper();

                    if (level == "0" || string.IsNullOrWhiteSpace(number)) continue;

                    if (number == partNumber.Trim().ToUpper())
                    {
                        var description = row[colDescription]?.ToString()?.Trim() ?? "";
                        string testRaw = colTest != null ? row[colTest]?.ToString()?.Trim().ToLower() ?? "" : "";

                        string testType = testRaw switch
                        {
                            var s when s.Contains("pl") || s.Contains("polarit") || s.Contains("pol") => "pl",
                            var s when s.Contains("val") || s.Contains("valeur") => "val",
                            var s when s.Contains("ras") || s.Contains("rien") || s == "2" => "ras",
                            _ => "ras"
                        };

                        return new ResultatValidation(number, description, testType);
                    }
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        // Les autres méthodes restent inchangées


        public async Task<(bool Success, string Message)> AjouterValeurVppAsync(string refProduit, string partNumber, string valeur, string? commentaire, int userMatricule)
        {
            string chemin = GetCheminPlm(refProduit);
            if (!File.Exists(chemin))
                return (false, "❌ Fichier PLM introuvable");

            try
            {
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

                using var stream = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
                using var reader = ExcelReaderFactory.CreateReader(stream);
                var result = reader.AsDataSet(new ExcelDataSetConfiguration { ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true } });
                var table = result.Tables[0];

                var colLevel = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower().Contains("level"))?.ColumnName;
                var colNumber = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "number")?.ColumnName;
                var colDescription = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower().Contains("description"))?.ColumnName;
                var colTest = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "test")?.ColumnName;

                if (colLevel == null || colNumber == null || colDescription == null)
                    return (false, "❌ Colonnes manquantes dans PLM.");

                foreach (DataRow row in table.Rows)
                {
                    var level = row[colLevel]?.ToString()?.Trim();
                    var number = row[colNumber]?.ToString()?.Trim()?.ToUpper();

                    if (level == "0" || string.IsNullOrWhiteSpace(number)) continue;

                    if (number == partNumber.Trim().ToUpper())
                    {
                        var description = row[colDescription]?.ToString()?.Trim() ?? "";

                        string testRaw = colTest != null ? row[colTest]?.ToString()?.Trim().ToLower() ?? "" : "";
                        string testType = testRaw switch
                        {
                            var s when s.Contains("pl") || s.Contains("polarité") || s.Contains("pol") => "pl",
                            var s when s.Contains("val") || s.Contains("valeur") => "val",
                            var s when s.Contains("ras") || s.Contains("rien") || s == "2" => "ras",
                            _ => "ras"
                        };

                        var vpp = new Vpp
                        {
                            CodeArticle = number,
                            Description = description,
                            Commentaire = commentaire,
                            Valeur_mesure = valeur,
                            RefProduit = refProduit,
                            UserMatricule = userMatricule,
                            Test = testType
                        };

                        _repo.Ajouter(vpp);
                        await _repo.SaveAsync();

                        return (true, $"✅ VPP ajouté : {number}");
                    }
                }

                return (false, "❌ Référence introuvable dans PLM.");
            }
            catch (Exception ex)
            {
                return (false, $"❌ Erreur : {ex.Message}");
            }
        }

        public async Task<bool> ExisteDansVppAsync(string refProduit, string partNumber)
        {
            return await _repo.ExisteAsync(refProduit, partNumber);
        }

        public async Task AjouterSansValeurAsync(string refProduit, string partNumber, string description, int userMatricule)
        {
            string chemin = GetCheminPlm(refProduit);
            if (!File.Exists(chemin)) return;

            Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

            using var stream = new FileStream(chemin, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = ExcelReaderFactory.CreateReader(stream);
            var result = reader.AsDataSet(new ExcelDataSetConfiguration { ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true } });
            var table = result.Tables[0];

            var colLevel = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower().Contains("level"))?.ColumnName;
            var colNumber = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "number")?.ColumnName;
            var colTest = table.Columns.Cast<DataColumn>().FirstOrDefault(c => c.ColumnName.Trim().ToLower() == "test")?.ColumnName;

            string testType = "ras";

            foreach (DataRow row in table.Rows)
            {
                var level = row[colLevel]?.ToString()?.Trim();
                var number = row[colNumber]?.ToString()?.Trim()?.ToUpper();

                if (level == "0" || string.IsNullOrWhiteSpace(number)) continue;

                if (number == partNumber.Trim().ToUpper())
                {
                    string testRaw = colTest != null ? row[colTest]?.ToString()?.Trim().ToLower() ?? "" : "";
                    testType = testRaw switch
                    {
                        var s when s.Contains("pl") || s.Contains("polarité") || s.Contains("pol") => "pl",
                        var s when s.Contains("val") || s.Contains("valeur") => "val",
                        var s when s.Contains("ras") || s.Contains("rien") || s == "2" => "ras",
                        _ => "ras"
                    };
                    break;
                }
            }

            var vpp = new Vpp
            {
                RefProduit = refProduit,
                CodeArticle = partNumber.ToUpper(),
                Description = description,
                UserMatricule = userMatricule,
                Valeur_mesure = "",
                Commentaire = "",
                Test = testType
            };

            _repo.Ajouter(vpp);
            await _repo.SaveAsync();
        }

        public async Task<Vpp?> ObtenirVppAsync(string refProduit, string codeArticle)
        {
            return await _repo.ObtenirVppAsync(refProduit, codeArticle);
        }

        public async Task<(bool success, string message)> AjouterValeurEtCommentaireAsync(string refProduit, string refBobine, string valeur, string? commentaire, string test)
        {
            var vpp = await _repo.ObtenirVppAsync(refProduit, refBobine);
            if (vpp == null)
                return (false, "❌ VPP non trouvé pour cette référence bobine.");

            if (!string.IsNullOrWhiteSpace(vpp.Valeur_mesure))
                return (false, $"❌ Une valeur est déjà saisie pour la bobine '{refBobine}'. Modification interdite.");

            vpp.Valeur_mesure = valeur;
            vpp.Commentaire = commentaire ?? "";
            vpp.Test = test;

            await _repo.SaveAsync();
            return (true, $"✅ Valeur ajoutée avec succès pour '{refBobine}'.");
        }

        public async Task<(bool Success, string Message)> SupprimerVpp(string refProduit, string codeArticle)
        {
            var vpp = await _repo.ObtenirVppAsync(refProduit, codeArticle);
            if (vpp == null)
                return (false, $"❌ Aucune bobine trouvée avec le code '{codeArticle}' pour '{refProduit}'.");

            _repo.Supprimer(vpp);
            await _repo.SaveAsync();
            return (true, $"🗑️ VPP supprimé : {codeArticle}");
        }

        public async Task<List<VppAvecNomDto>> GetAllAvecNomAsync(string refProduit)
        {
            return await _repo.GetAllWithUserAsync(refProduit);
        }

       
    }
}

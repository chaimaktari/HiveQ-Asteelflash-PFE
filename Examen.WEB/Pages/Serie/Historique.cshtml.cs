using Asteel.ApplicationCore.Interfaces_Service.Serie.Cahier_de_Passasion;
using Asteel.ApplicationCore.Record.Serie.historique;
using Asteel.ApplicationCore.Services.Serie.Cahier_de_Passasion;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using DocumentFormat.OpenXml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text;

namespace Examen.WEB.Pages.Serie
{
    public class HistoriqueModel : PageModel
    {
        private readonly ISuiviParReferenceService _service;


        public HistoriqueModel(ISuiviParReferenceService service)
        {
            _service = service;
        }

        public List<SuiviReferenceWithUserDto> References { get; set; } = new();

        public async Task<IActionResult> OnGetDataAsync()
        {
            var data = await _service.GetAllRefAsync();
            return new JsonResult(data);
        }


        public async Task<IActionResult> OnGetDownloadWordAsync()
        {
            var liste = await _service.GetAllRefAsync();
            if (liste == null || !liste.Any())
                return Content("❌ Aucun suivi trouvé.");

            byte[] wordBytes;

            using (var memStream = new MemoryStream())
            {
                using (var doc = WordprocessingDocument.Create(memStream, WordprocessingDocumentType.Document, true))
                {
                    var mainPart = doc.AddMainDocumentPart();
                    mainPart.Document = new Document();
                    var body = new Body();

                    // Titre centré
                    body.Append(new Paragraph(
                        new ParagraphProperties(new Justification { Val = JustificationValues.Center }),
                        new Run(
                            new RunProperties(new Bold(), new FontSize { Val = "40" }),
                            new Text("📝 Historique des Références")
                        )
                    ));

                    // === TABLEAU PRINCIPAL ===
                    var tableSuivis = new Table(
                        new TableProperties(
                            new TableBorders(
                                new TopBorder { Val = BorderValues.Single, Size = 6 },
                                new BottomBorder { Val = BorderValues.Single, Size = 6 },
                                new LeftBorder { Val = BorderValues.Single, Size = 6 },
                                new RightBorder { Val = BorderValues.Single, Size = 6 },
                                new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                                new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
                            )
                        )
                    );

                    // En-tête
                    tableSuivis.Append(new TableRow(
                        new TableCell(new Paragraph(new Run(new Text("Référence")))),
                        new TableCell(new Paragraph(new Run(new Text("Utilisateur")))),
                        new TableCell(new Paragraph(new Run(new Text("Début")))),
                        new TableCell(new Paragraph(new Run(new Text("Fin")))),
                        new TableCell(new Paragraph(new Run(new Text("Import")))),
                        new TableCell(new Paragraph(new Run(new Text("Ligne")))),
                        new TableCell(new Paragraph(new Run(new Text("Défauts"))))
                    ));

                    foreach (var suivi in liste)
                    {
                        tableSuivis.Append(new TableRow(
                            new TableCell(new Paragraph(new Run(new Text(suivi.ReferanceCartes ?? "")))),
                            new TableCell(new Paragraph(new Run(new Text(suivi.NomComplet ?? "")))),
                            new TableCell(new Paragraph(new Run(new Text(suivi.HeureDebut.ToString(@"hh\:mm"))))),
                            new TableCell(new Paragraph(new Run(new Text(suivi.HeureFin.ToString(@"hh\:mm"))))),
                            new TableCell(new Paragraph(new Run(new Text(suivi.DateImport.ToString("dd/MM/yyyy"))))),
                            new TableCell(new Paragraph(new Run(new Text(suivi.ligne ?? "")))),
                            new TableCell(new Paragraph(new Run(new Text((suivi.Defauts?.Count ?? 0).ToString()))))
                        ));

                        // === Si défauts, afficher tableau juste après ===
                        if (suivi.Defauts != null && suivi.Defauts.Any())
                        {
                            var tableDefauts = new Table(
                                new TableProperties(
                                    new TableBorders(
                                        new TopBorder { Val = BorderValues.Single, Size = 6 },
                                        new BottomBorder { Val = BorderValues.Single, Size = 6 },
                                        new LeftBorder { Val = BorderValues.Single, Size = 6 },
                                        new RightBorder { Val = BorderValues.Single, Size = 6 },
                                        new InsideHorizontalBorder { Val = BorderValues.Single, Size = 6 },
                                        new InsideVerticalBorder { Val = BorderValues.Single, Size = 6 }
                                    )
                                )
                            );

                            // En-tête défauts
                            tableDefauts.Append(new TableRow(
                                new TableCell(new Paragraph(new Run(new Text("Ref Composant")))),
                                new TableCell(new Paragraph(new Run(new Text("PartNumber")))),
                                new TableCell(new Paragraph(new Run(new Text("Quantité")))),
                                new TableCell(new Paragraph(new Run(new Text("Typologie")))),
                                new TableCell(new Paragraph(new Run(new Text("Actions Pilote")))),
                                new TableCell(new Paragraph(new Run(new Text("Commentaire")))),
                                new TableCell(new Paragraph(new Run(new Text("Image")))),
                                new TableCell(new Paragraph(new Run(new Text("#Intervention"))))
                            ));

                            foreach (var def in suivi.Defauts)
                            {
                                tableDefauts.Append(new TableRow(
                                    new TableCell(new Paragraph(new Run(new Text(def.RefComposant ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.PartNumber ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.Quantite.ToString())))),
                                    new TableCell(new Paragraph(new Run(new Text(def.Typologie ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.ActionPilote ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.Commentaire ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.ImageBase64 ?? "")))),
                                    new TableCell(new Paragraph(new Run(new Text(def.NumIntervention.ToString()))))
                                ));
                            }

                            // Ajouter le tableau défauts à la suite
                            body.Append(tableDefauts);
                        }
                    }

                    body.Append(tableSuivis);

                    mainPart.Document.Append(body);
                    mainPart.Document.Save();
                }

                wordBytes = memStream.ToArray();
            }

            return File(
                wordBytes,
                "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                $"Historique_References_{DateTime.Now:yyyyMMdd_HHmm}.docx"
            );
        }






    }
}

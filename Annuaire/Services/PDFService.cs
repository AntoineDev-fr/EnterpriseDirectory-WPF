using System;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Annuaire.Services
{
    public static class PdfService
    {
        public static string Generate(Salarie s, string folder)
        {
            
            QuestPDF.Settings.License = LicenseType.Community;

            
            Directory.CreateDirectory(folder);

            
            var file = $"{San(s.Nom)}_{San(s.Prenom)}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";
            var path = Path.Combine(folder, file);

            Document.Create(c =>
            {
                c.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(2, Unit.Centimetre);

                    
                    p.Header()
                        .Text("Fiche salarié")
                        .SemiBold()
                        .FontSize(18)
                        .AlignCenter();

                    
                    p.Content().Column(col =>
                    {
                        col.Spacing(6);
                        col.Item().Text($"Nom : {s.Nom ?? ""}");
                        col.Item().Text($"Prénom : {s.Prenom ?? ""}");
                        col.Item().Text($"Email : {s.Email ?? ""}");
                        col.Item().Text($"Téléphone fixe : {s.TelephoneFixe ?? ""}");
                        col.Item().Text($"Téléphone portable : {s.TelephonePortable ?? ""}");
                        col.Item().Text($"Service : {s.Service?.Nom ?? ""}");
                        col.Item().Text($"Site : {s.Site?.Ville ?? ""}");
                    });

                    
                    p.Footer()
                        .AlignRight()
                        .Text($"Document généré le {DateTime.Now:dd/MM/yyyy HH:mm}");
                });
            }).GeneratePdf(path);

            return path;
        }

        private static string San(string? s) =>
            string.IsNullOrWhiteSpace(s)
                ? "NA"
                : string.Concat(s.Split(Path.GetInvalidFileNameChars()));

       

    }
}

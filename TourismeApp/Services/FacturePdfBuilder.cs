using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using TourismeApp.Models;

public static class FacturePdfBuilder
{
    public static Document Build(Facture facture, HttpContext http)
    {
        var logoPath = Path.Combine(
            Directory.GetCurrentDirectory(),
            "wwwroot/images/logo.png"
        );

        return Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4);
                page.Margin(40);
                page.DefaultTextStyle(x => x.FontSize(13));

                // ================= HEADER =================
                page.Header().Row(row =>
                {
                    row.ConstantColumn(100)
                        .Image(logoPath, ImageScaling.FitWidth);

                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("SAFARY AGENCY")
                            .Bold().FontSize(22).FontColor("#C49A3B");

                        col.Item().Text("Facture officielle")
                            .FontSize(12).FontColor("#777");
                    });
                });

                // ================= CONTENT =================
                page.Content().Column(col =>
                {
                    col.Spacing(10);

                    col.Item().AlignCenter().Text($"FACTURE N° {facture.NumeroFacture}")
                        .Bold().FontSize(20).FontColor("#C49A3B");

                    col.Item().AlignCenter().Text($"Date : {facture.DateFacture:dd/MM/yyyy}");

                    col.Item().LineHorizontal(1);

                    col.Item().Text("Client").Bold();
                    col.Item().Text($"{facture.Reservation.Client.Nom}");
                    col.Item().Text($"{facture.Reservation.Client.Email}");

                    col.Item().PaddingVertical(10);

                    col.Item().Text("Offre").Bold();
                    col.Item().Text($"{facture.Reservation.OffreTouristique.Titre}");
                    col.Item().Text($"{facture.Reservation.OffreTouristique.Destination}");
                    col.Item().Text($"Personnes : {facture.Reservation.NombrePersonnes}");

                    col.Item().PaddingVertical(10);

                    col.Item().AlignRight().Text($"TOTAL : {facture.Total} DH")
                        .Bold().FontSize(18).FontColor("#000");
                });

                page.Footer()
                    .AlignCenter()
                    .Text("Merci pour votre confiance — Safary Agency ✨")
                    .FontSize(11).FontColor("#999");
            });
        });
    }
}

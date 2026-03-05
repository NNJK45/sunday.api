using iText.IO.Image;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using iText.Layout.Properties;

class Program
{
    static void Main()
    {
        string filePath = "Rapport_Statistiques_Event.pdf";
        string imagePath = "event_image.jpg"; // Remplacez par le chemin réel de l'image

        using (PdfWriter writer = new PdfWriter(filePath))
        {
            using (PdfDocument pdf = new PdfDocument(writer))
            {
                Document document = new Document(pdf);

                // Titre
                document.Add(new Paragraph("Rapport de Statistiques de l'Événement").SetBold().SetFontSize(18).SetTextAlignment(TextAlignment.CENTER));

                // Création d'un tableau pour structurer les informations générales et l'image
                Table mainTable = new Table(2).UseAllAvailableWidth();

                Cell infoCell = new Cell().SetVerticalAlignment(VerticalAlignment.MIDDLE)
                                         .Add(new Paragraph("1. Informations Générales").SetBold())
                                         .Add(new Paragraph("Nom de l'événement : [Nom de l’événement]"))
                                         .Add(new Paragraph("Date de l'événement : [Date]"))
                                         .Add(new Paragraph("\n2. Données de Billetterie").SetBold())
                                         .Add(new Paragraph("Nombre total de places prévues à la vente : [X]"))
                                         .Add(new Paragraph("Nombre total de places vendues : [Y]"))
                                         .Add(new Paragraph("Nombre de places non vendues : [X - Y]"));
                mainTable.AddCell(infoCell);

                if (File.Exists(imagePath))
                {
                    Image eventImage = new Image(ImageDataFactory.Create(imagePath)).ScaleToFit(200, 200);
                    Cell imageCell = new Cell().Add(eventImage).SetTextAlignment(TextAlignment.RIGHT);
                    mainTable.AddCell(imageCell);
                }
                else
                {
                    mainTable.AddCell(new Cell()); // Cellule vide si pas d'image
                }

                document.Add(mainTable);

                // Détail des Ventes par Forfait
                document.Add(new Paragraph("3. Détail des Ventes par Forfait").SetBold());
                Table table = new Table(4);
                table.AddCell("Forfait");
                table.AddCell("Nombre de places vendues");
                table.AddCell("Prix unitaire");
                table.AddCell("Revenus générés");
                table.AddCell("[Forfait 1]"); table.AddCell("[Nb places]"); table.AddCell("[Prix]"); table.AddCell("[Total]");
                table.AddCell("[Forfait 2]"); table.AddCell("[Nb places]"); table.AddCell("[Prix]"); table.AddCell("[Total]");
                table.AddCell("[Forfait 3]"); table.AddCell("[Nb places]"); table.AddCell("[Prix]"); table.AddCell("[Total]");
                table.AddCell("Total"); table.AddCell("Y"); table.AddCell(""); table.AddCell("[Montant total]");
                document.Add(table);

                // Participation Effective
                document.Add(new Paragraph("4. Participation Effective").SetBold());
                document.Add(new Paragraph("Nombre total de participants scannés à l’entrée : [Z]"));
                document.Add(new Paragraph("Taux de participation (par rapport aux ventes) : [(Z/Y) * 100] %"));

                // Revenus Générés
                document.Add(new Paragraph("5. Revenus Générés").SetBold());
                document.Add(new Paragraph("Total des revenus générés : [Montant total]"));
                document.Add(new Paragraph("Taux de remplissage de l’événement : [(Y/X) * 100] %"));

                // Analyse et Recommandations
                document.Add(new Paragraph("6. Analyse et Recommandations").SetBold());
                document.Add(new Paragraph("Points forts : [Exemples de réussites]"));
                document.Add(new Paragraph("Points à améliorer : [Axes d’amélioration pour la prochaine édition]"));
                document.Add(new Paragraph("Recommandations : Suggestions pour optimiser la vente des billets et la participation."));
            }
        }

        Console.WriteLine("PDF généré avec succès : " + filePath);
    }
}
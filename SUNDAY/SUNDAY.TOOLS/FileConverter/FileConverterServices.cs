using DinkToPdf;
using DinkToPdf.Contracts;
using Firebase.Storage;
using iText.IO.Image;
using iText.Kernel.Colors;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Action;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Properties;
using RazorLight;
using SUNDAY.DTO.Event.Results;
using SUNDAY.DTO.Participant.Results;
using SUNDAY.TOOLS.Crypto;
using SUNDAY.TOOLS.FileConverter.Interfaces;
using SUNDAY.TOOLS.FileConverter.RazorTemplates;
using Image = iText.Layout.Element.Image;

namespace SUNDAY.TOOLS.FileConverter
{
    public class FileConverterServices : IFileConverterServices
    {
        private readonly IConverter _converter;

        public FileConverterServices(IConverter converter)
        {
            _converter = converter;
        }


        public async Task<string> HTMLtoPDFITextAsync(string code, string userName,
            string organisateur, string emailOrganisateur, string phoneOrganisateur, string eventTitle,
            string eventStartDate, string eventStartHour, string eventEndDate,
            string eventEndHour, string address, string onLineMeetUrl, string price, string eventCover,
            string contact, string outputPath)
        {
            string downloadUrl = "";
            string encryptedUserNameCode = (userName + "|" + code).Encrypt();
            byte[]? file = null;
            try
            {
                using (MemoryStream memoryStream = new MemoryStream())
                {
                    PdfWriter writer = new PdfWriter(memoryStream);
                    PdfDocument pdf = new PdfDocument(writer);
                    pdf.SetDefaultPageSize(iText.Kernel.Geom.PageSize.A4.Rotate());  // A4 en paysage
                    Document document = new Document(pdf);

                    string eventThumbnail = eventCover != null && eventCover.Length > 0 ? eventCover : "https://www.sunday-org.com/assets/img/backgrounds/event.jpg";

                    // Création du tableau avec 3 colonnes
                    var table = new Table(UnitValue.CreatePercentArray(new float[] { 1f, 1f, 1f }))
                        .SetWidth(UnitValue.CreatePercentValue(100))
                        .SetHorizontalAlignment(HorizontalAlignment.CENTER)
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .SetBorder(iText.Layout.Borders.Border.NO_BORDER); // Retirer les bordures du tableau

                    // Première colonne: Titre et Image
                    var firstCell = new Cell()
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .SetBorder(iText.Layout.Borders.Border.NO_BORDER) // Retirer les bordures de la cellule
                        .Add(new Paragraph(eventTitle.ToUpperInvariant())
                            .SetFontSize(20)
                            .SetBold()
                            .SetMarginBottom(20)
                            .SetTextAlignment(TextAlignment.CENTER))
                        .Add(new Image(iText.IO.Image.ImageDataFactory.Create(eventThumbnail))
                            .SetAutoScale(true)
                            .SetWidth(300)
                            .SetHeight(180)
                            .SetObjectFit(ObjectFit.COVER))
                    .Add(new Paragraph(new Link("Ticket généré par SUNDAY", PdfAction.CreateURI("https://www.sunday-org.com")))
                        .SetFontSize(8)
                        .SetTextAlignment(TextAlignment.CENTER).SetMarginTop(10));

                    // Deuxième colonne: QR Code, Dates, Heures, Lieu
                    var secondCell = new Cell()
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBorder(iText.Layout.Borders.Border.NO_BORDER) // Retirer les bordures de la cellule
                        .Add(new Image(iText.IO.Image.ImageDataFactory.Create("https://api.qrserver.com/v1/create-qr-code/?data=" + encryptedUserNameCode + "&amp;size=100x100"))
                            .SetWidth(100)
                            .SetHeight(100)
                            .SetHorizontalAlignment(HorizontalAlignment.CENTER))
                        .Add(new Paragraph("\nDate début: " + eventStartDate + " \nHeure début: " + eventStartHour) // Ajouter un espace avant la date
                            .SetMarginBottom(10))
                        .Add(new Paragraph("Date fin: " + eventEndDate + " \nHeure fin: " + eventEndHour)
                            .SetMarginBottom(10))
                        .Add(new Paragraph(address.ToUpperInvariant())
                        .SetFontSize(12));
                    if (!string.IsNullOrEmpty(onLineMeetUrl))
                    {
                        secondCell.Add(new Paragraph(new Link("Lien de participation: " + onLineMeetUrl, PdfAction.CreateURI(onLineMeetUrl))));
                    }

                    // Troisième colonne: Informations Participant, Organisateur
                    var thirdCell = new Cell()
                        .SetVerticalAlignment(VerticalAlignment.MIDDLE)
                        .SetTextAlignment(TextAlignment.CENTER)
                        .SetBorder(iText.Layout.Borders.Border.NO_BORDER) // Retirer les bordures de la cellule
                        .Add(new Paragraph(userName)
                            .SetFontSize(20)
                            .SetBold())
                        .Add(new Paragraph(contact))
                        .Add(new Paragraph("Prix du billet: XAF" + price)
                            .SetMarginTop(20)
                            .SetMarginBottom(20))
                        .Add(new Paragraph("Contact Organisateur")
                            .SetFontSize(20)
                            .SetBold()
                            .SetMarginBottom(10))
                        .Add(new Paragraph(organisateur).SetMarginBottom(5))
                        .Add(new Paragraph("Email: " + emailOrganisateur).SetMarginBottom(5))
                        .Add(new Paragraph("Téléphone: " + phoneOrganisateur));

                    // Ajouter les cellules au tableau
                    table.AddCell(firstCell);
                    table.AddCell(secondCell);
                    table.AddCell(thirdCell);

                    // Ajouter le tableau au document
                    document.Add(table);

                    // Ajouter un paragraphe à la fin du tableau
                    var additionalParagraph = new Paragraph("Pour être valable, ce billet électronique est soumis aux conditions générales de vente de SUNDAY, et le cas échéant à celles de l'organisateur que vous avez accepté lors de la commande. RAPPEL : Ce billet est non remboursable. Sauf accord contraire de l'organisateur, ce billet est personnel, incessible et non échangeable. CONTRÔLE : L'accès à l'événement est soumis au contrôle de validité de votre billet. Ce billet est uniquement valable pour le lieu, la séance, la date et l'heure précis de l'événement. Passé l'heure de début, l'accès à l'événement n'est plus garanti et ne donne droit à aucun remboursement. Nous vous conseillons par conséquent d'arriver avant le début de l'événement. Les billets partiellement imprimés, souillés, endommagés ou illisibles seront considérés comme non valables et pourront être refusés par l'organisateur. L'organisateur se réserve également le droit d'accepter ou refuser les autres supports, notamment électroniques (tablette, etc.). Chaque billet est muni d'un code QR permettant l'accès à l'événement à une seule personne. Pour être valable, ce billet ne doit pas avoir fait l'objet d'une opposition ou d'un impayé, auquel cas le code QR serait désactivé. Lors des contrôles, vous devez obligatoirement être muni de votre billet imprimé ou non. Suite au contrôle, ce billet doit être conservé jusqu'à la fin de l'événement. FRAUDE : Il est interdit de reproduire, d'utiliser une copie, de dupliquer, de contrefaire ce billet de quelque manière que ce soit, sous peine de poursuites pénales. De même, toute commande effectuée à l'aide d'un moyen de paiement illicite pour se procurer un billet entraînera des poursuites pénales et l'invalidité de ce billet. RESPONSABILITÉ : L'acheteur demeure responsable de l'utilisation qui est faite des billets, ainsi en cas de perte, de vol ou de duplication d'un billet valide, seule la première personne détentrice du billet pourra accéder à l'événement. SUNDAY décline toute responsabilité pour les anomalies pouvant survenir en cours de commande, de traitement ou d'impression du billet dans la mesure où il ne les a pas provoquées intentionnellement ou par suite de négligence en cas de perte, vol ou utilisation illicite du billet. L'ÉVÉNEMENT : Les événements restent et demeurent sous la seule responsabilité de l'organisateur. L'acquisition de ce billet emporte le cas échéant adhésion au règlement intérieur du lieu de l'événement et/ou de l'organisateur. En cas d'annulation ou de report de l'événement, le remboursement de ce billet sera soumis aux conditions de l'organisateur qui perçoit les recettes de la vente des billets.")
                        .SetTextAlignment(TextAlignment.JUSTIFIED)
                        .SetMarginTop(20)
                        .SetFontSize(9);

                    document.Add(additionalParagraph);

                    // Close the document
                    document.Close();
                    file = memoryStream.ToArray();
                }

                using (var memoryStream = new MemoryStream(file))
                {
                    // Construct FirebaseStorage with path to where you want to upload the file and put it there
                    var task = new FirebaseStorage("sunday-80a20.appspot.com")
                     .Child(outputPath)
                     .PutAsync(memoryStream);

                    // Track progress of the upload
                    task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                    // Await the task to wait until upload is completed and get the download url
                    downloadUrl = await task;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

            return downloadUrl;
        }

        public async Task<string> PDFITextGeneratorAsync(string code, string userName,
            string organisateur, string emailOrganisateur,
            string phoneOrganisateur, string eventTitle,
            string eventStartDate, string eventStartHour,
            string eventEndDate, string eventEndHour, string address,
            string onLineMeetUrl, string package, string price, string eventCover,
            string contact)
        {

            var outputPath = $"{userName}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_ticket.pdf";
            string downloadUrl = "";
            string encryptedUserNameCode = (userName + "|" + code).Encrypt();
            byte[]? file = null;

            using (MemoryStream memoryStream = new MemoryStream())
            {

                PdfWriter writer = new PdfWriter(memoryStream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                string eventThumbnail = eventCover != null && eventCover.Length > 0 ? eventCover : "https://www.sunday-org.com/assets/img/backgrounds/event.jpg";

                // DEFINITION DU TITRE
                float recWidth = 500;
                float recHeight = 80;

                Div rectangleTitle = new Div()
                .SetWidth(recWidth)
                .SetHeight(recHeight)
                .SetFixedPosition(25, 720, 550)
                .SetBorder(new SolidBorder(ColorConstants.BLACK, 1))
                .SetTextAlignment(TextAlignment.CENTER)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE);

                rectangleTitle.Add(new Paragraph("TICKET D'ACCES")
                .SetFontSize(48)
                .SetBold());

                document.Add(rectangleTitle);

                Div divContainRight = new Div()
                .SetHeight(655)
                .SetFixedPosition(325, 40, 250);



                // DEFINITION DE L'IMAGE
                Div rectangleImage = new Div()
                .SetWidth(250)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE);

                string link_image = eventThumbnail;
                Image image = scaleImage(link_image, 250, 350);
                image.SetFixedPosition(325, 695 - image.GetImageScaledHeight());
                document.Add(image);
                rectangleImage.SetHeight(image.GetImageScaledHeight())
           .SetTextAlignment(TextAlignment.CENTER)
           .SetVerticalAlignment(VerticalAlignment.MIDDLE);
                divContainRight.Add(rectangleImage);

                // DEFINITION DE CGV
                Div rectSpace = new Div()
                .SetHeight(15);
                divContainRight.Add(rectSpace);

                Div rectangleCGV = new Div()
                .SetHeight(360)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.TOP);


                Div rectangleCGVTitle = new Div()
                .SetHeight(25)
                .SetWidth(250)
                .SetTextAlignment(TextAlignment.CENTER)
                .SetBackgroundColor(ColorConstants.BLACK)
                .SetVerticalAlignment(VerticalAlignment.MIDDLE);

                rectangleCGVTitle.Add(new Paragraph("CONDITIONS GENERALES DE VENTES")
                .SetFontSize(13)
                .SetFontColor(ColorConstants.WHITE)
                .SetBold());

                rectangleCGV.Add(rectangleCGVTitle);

                rectangleCGV.Add(new Paragraph(" Pour être valable, ce billet électronique est soumis aux conditions générales de vente de SUNDAY EVENTS, et le cas échéant à celles de l’organisateur que vous avez accepté lors de la commande. RAPPEL : Ce billet est non remboursable. Sauf accord contraire de l’organisateur, ce billet est personnel, incessible et non échangeable. CONTRÔLE : L’accès à l’événement est soumis au contrôle de validité de votre billet. Ce billet est uniquement valable pour le lieu, la séance, la date et l’heure précis de l’événement. Passé l’heure de début, l’accès à l’événement n’est plus garanti et ne donne droit à aucun remboursement. Nous vous conseillons par conséquent d’arriver avant le début de l’événement. Les billets partiellement imprimés, souillés, endommagés ou illisibles seront considérés comme non valables et pourront être refusés par l’organisateur. L’organisateur se réserve également le droit d’accepter ou refuser les autres supports, notamment électroniques (tablette, etc.). Chaque billet est muni d’un code QR permettant l’accès à l’événement à une seule personne. Pour être valable, ce billet ne doit pas avoir fait l’objet d’une opposition ou d’un impayé, auquel cas le code QR serait désactivé. Lors des contrôles, vous devez obligatoirement être muni de votre billet imprimé ou non. Suite au contrôle, ce billet doit être conservé jusqu’à la fin de l’événement. FRAUDE : Il est interdit de reproduire, d’utiliser une copie, de dupliquer, de contrefaire ce billet de quelque manière que ce soit, sous peine de poursuites pénales. De même, toute commande effectuée à l’aide d’un moyen de paiement illicite pour se procurer un billet entraînera des poursuites pénales et l’invalidité de ce billet. RESPONSABILITÉ : L’acheteur demeure responsable de l’utilisation qui est faite des billets, ainsi en cas de perte, de vol ou de duplication d’un billet valide, seule la première personne détentrice du billet pourra accéder à l’événement. SUNDAY EVENTS décline toute responsabilité pour les anomalies pouvant survenir en cours de commande, de traitement ou d’impression du billet dans la mesure où il ne les a pas provoquées intentionnellement ou par suite de négligence en cas de perte, vol ou utilisation illicite du billet. L’ÉVÉNEMENT : Les événements restent et demeurent sous la seule responsabilité de l’organisateur. L’acquisition de ce billet emporte le cas échéant adhésion au règlement intérieur du lieu de l’événement et/ou de l’organisateur. En cas d’annulation ou de report de l’événement, le remboursement de ce billet sera soumis aux conditions de l’organisateur qui perçoit les recettes de la vente des billets. ")
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetFontSize(6));

                divContainRight.Add(rectangleCGV);

                document.Add(divContainRight);


                // DEFINITION INFO TICKET
                Div rectangleInfoTicket = new Div()
                .SetHeight(660)
                .SetFixedPosition(25, 40, 290)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.TOP);

                // EVENT TITLE
                rectangleInfoTicket.Add(new Paragraph(eventTitle)
                .SetTextAlignment(TextAlignment.LEFT)
                .SetBold()
                .SetFixedLeading(22)
                .SetFontSize(20))
                .SetMarginBottom(50);

                Div rectVille = new Div()
            .SetHeight(50)
            .SetWidth(250)
            .SetTextAlignment(TextAlignment.LEFT)
            .SetVerticalAlignment(VerticalAlignment.TOP);

                rectVille.Add(new Paragraph(address)
                .SetMarginTop(5)
                .SetHeight(100)
                .SetFixedLeading(18)
                .SetFontSize(16));
                rectangleInfoTicket.Add(rectVille);

                Div divName = new Div()
                .SetMarginTop(-5)
                .SetWidth(250);
                rectangleInfoTicket.Add(divName);

                divName.Add(new Paragraph(userName)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetFontSize(20));

                rectangleInfoTicket.Add(new Paragraph(contact)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                //.SetBold()
                .SetMarginTop(-10)
                .SetFontSize(17));


                rectangleInfoTicket.Add(new Paragraph(eventStartDate)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetMarginTop(-0)
                .SetFontSize(20));

                rectangleInfoTicket.Add(new Paragraph(eventStartHour)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetMarginTop(-8)
                .SetFontSize(17));

                Div lineSep = new Div()
                .SetHeight(1)
                .SetWidth(250)
                .SetBackgroundColor(ColorConstants.BLACK);
                rectangleInfoTicket.Add(lineSep);

                rectangleInfoTicket.Add(new Paragraph(eventEndDate)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetFontSize(20));

                rectangleInfoTicket.Add(new Paragraph(eventEndHour)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                //.SetBold()
                .SetMarginTop(-8)
                .SetFontSize(17));

                Div lineSep1 = new Div()
                .SetHeight(1)
                .SetWidth(250)
                .SetBackgroundColor(ColorConstants.BLACK);
                rectangleInfoTicket.Add(lineSep1);

                Div lineSepSpace = new Div()
                .SetHeight(15)
                .SetWidth(250);
                rectangleInfoTicket.Add(lineSepSpace);

                rectangleInfoTicket.Add(new Paragraph(package.ToUpper())
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetMarginTop(-8)
                .SetFontSize(22));

                rectangleInfoTicket.Add(new Paragraph("XAF" + price)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetMarginTop(-8)
                .SetFontSize(18));


                Div divQrCode = new Div()
                .SetHeight(100)
                .SetMarginLeft(0)
                .SetWidth(100);
                rectangleInfoTicket.Add(divQrCode);

                string link_qrCode = "https://api.qrserver.com/v1/create-qr-code/?data=" + encryptedUserNameCode + "&amp";
                Image imageQrCode = scaleImage(link_qrCode, 100, 100);
                divQrCode.Add(imageQrCode);


                // AFFICHAGE LIEN DE PARTICIPATION
                if (onLineMeetUrl.Count() != 0)
                {
                    rectangleInfoTicket.Add(new Paragraph("Lien de participation : ")
                    .SetTextAlignment(TextAlignment.JUSTIFIED)
                    .SetMarginTop(10)
                    .SetBold()
                    .SetFontSize(14));

                    rectangleInfoTicket.Add(new Paragraph(onLineMeetUrl)
                    .SetTextAlignment(TextAlignment.JUSTIFIED)
                    .SetMarginTop(-5)
                    .SetFontSize(12));
                }


                // DEFINITION INFO ORGANISATEUR
                Div rectangleInfoOrganisateur = new Div()
                .SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.TOP);

                Div divTexteOrganisateur = new Div()
                .SetWidth(130)
                .SetBackgroundColor(ColorConstants.BLACK);

                divTexteOrganisateur.Add(new Paragraph("ORGANISATEUR")
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetFontSize(16))
                .SetMarginTop(10)
                .SetFontColor(ColorConstants.WHITE);

                rectangleInfoOrganisateur.Add(divTexteOrganisateur);

                rectangleInfoOrganisateur.Add(new Paragraph(organisateur)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetBold()
                .SetFontSize(16));

                rectangleInfoOrganisateur.Add(new Paragraph(emailOrganisateur)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetFontSize(12));

                rectangleInfoOrganisateur.Add(new Paragraph(phoneOrganisateur)
                .SetTextAlignment(TextAlignment.JUSTIFIED)
                .SetFontSize(12));

                rectangleInfoTicket.Add(rectangleInfoOrganisateur);

                document.Add(rectangleInfoTicket);


                Div rectTextFinal = new Div()
                .SetHeight(30)
                .SetFixedPosition(25, 10, 550)
                .SetTextAlignment(TextAlignment.CENTER)
                //.SetBorder(new SolidBorder(ColorConstants.BLACK, 1))
                .SetVerticalAlignment(VerticalAlignment.TOP);

                rectTextFinal.Add(new Paragraph("Ticket généré par Sunday Events. No: " + Guid.NewGuid().ToString().Replace("-", "").Substring(0, 8).ToString())
                .SetFontSize(13)
                .SetFontColor(ColorConstants.BLACK)
                .SetBold());
                document.Add(rectTextFinal);
                // Close the document
                document.Close();
                file = memoryStream.ToArray();
            }

            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(outputPath)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }

            return downloadUrl;
        }

        /// <summary>
        /// Generate a PDF ticket - v2
        /// </summary>
        public async Task<string> PDFITextGeneratorV2Async(bool paiementCash, string code, string userName,
            string organisateur, string emailOrganisateur,
            string phoneOrganisateur, string eventTitle,
            DateTime eventStartDatetime,
            DateTime eventEndDatetime, string address, string place,
            string onLineMeetUrl, string package, string price, string eventCover,
            string contact, string numeroPlace = "N/A")
        {

            var outputPath = $"{userName.Replace(" ", "")}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_ticket.pdf";
            string downloadUrl = "";
            string encryptedUserNameCode = (userName + "|" + code).Encrypt();
            byte[]? file = null;

            var basePath = System.IO.Path.Combine(AppContext.BaseDirectory, "FileConverter", "RazorTemplates");
            var engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(basePath)
            .UseMemoryCachingProvider()
            .Build();

            string resourcePath = $"Ticket.cshtml";

            var eventImage = await ImageUrlToBase64.ConvertImage(eventCover ?? "https://www.sunday-org.com/assets/img/backgrounds/event.jpg");
            var qrCode = await ImageUrlToBase64.ConvertImage("https://api.qrserver.com/v1/create-qr-code/?data=" + encryptedUserNameCode + "&amp;size=100x100");
            var sundayLogo = await ImageUrlToBase64.ConvertImage("https://www.sunday-org.com/assets/img/logos/sunday-update-logo.png");

            var model = new TicketModel()
            {
                Base64EventImage = eventImage,
                Base64QrCode = qrCode,
                Base64SundayLogo = sundayLogo,
                EndDate = eventEndDatetime,
                EventTitle = eventTitle,
                Location = address,
                Place = place,
                Code = code,
                NumeroPlace = numeroPlace,
                Organisateur = organisateur,
                ParticipantName = userName,
                StartDate = eventStartDatetime,
                TicketType = package,
                PaiementCash = paiementCash
            };

            var result = await engine.CompileRenderAsync(resourcePath, model);

            file = _converter.Convert(new HtmlToPdfDocument()
            {
                GlobalSettings = { ColorMode = ColorMode.Color, Orientation = Orientation.Portrait, PaperSize = PaperKind.A5,

                Margins = new MarginSettings{Bottom=0,Left=0,Right=0,Top=0 } },
                Objects =
                {
                    new ObjectSettings()
                    {
                        HtmlContent = result,
                        WebSettings = { DefaultEncoding = "utf-8", LoadImages = true, EnableIntelligentShrinking = true },
                        LoadSettings= {BlockLocalFileAccess= false },

                    }
                }
            });

            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(outputPath)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }

            return downloadUrl;
        }


        public Image scaleImage(string link_img, float targetWidth, float targetHeight)
        {
            ImageData imageData = ImageDataFactory.Create(link_img);
            Image image = new Image(imageData);

            float maxWidth = targetWidth;
            float maxHeight = targetHeight;

            if (maxHeight > 345)
            {
                maxHeight = 345;
            }

            float imgWidth = image.GetImageWidth();
            float imgHeight = image.GetImageHeight();

            float widthScale = maxWidth / imgWidth;
            float heightScale = maxHeight / imgHeight;
            float scale = Math.Min(widthScale, heightScale);

            image.ScaleAbsolute(imgWidth * scale, imgHeight * scale);

            return image;

        }


        public async Task<string> GenerateParticipantListPdf(
            List<EventParticipantResult> participants, string eventName, int f = 0)
        {
            var outputPath = $"{eventName.Replace(" ", "_")}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_list.pdf";

            if (f == 1)
                outputPath = $"{eventName.Replace(" ", "_")}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_présent_list.pdf";

            else if (f == 2)
                outputPath = $"{eventName.Replace(" ", "_")}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_abscent_list.pdf";

            string downloadUrl = "";

            byte[]? file = null;
            using (MemoryStream memoryStream = new MemoryStream())
            {
                PdfWriter writer = new PdfWriter(memoryStream);
                PdfDocument pdf = new PdfDocument(writer);
                Document document = new Document(pdf);

                // ✅ Ajouter le logo
                string logoPath = "https://www.sunday-org.com/assets/img/logos/sunday-update-logo.png"; // Chemin vers le logo
                Image imageQrCode = scaleImage(logoPath, 250, 300);
                document.Add(imageQrCode);
                float[] dimensions = new float[] { 2, 4, 3, 3 };
                string statut = string.Empty;
                if (f == 1)
                {
                    statut = "Présents à l'évent ";
                    dimensions = new float[] { 2, 2, 3, 2, 3 };
                }
                else if (f == 2)
                    statut = "Absents à l'évent ";



                // ✅ Ajouter le titre
                document.Add(new Paragraph($"Liste des Participants {statut}")
                    .SetFontSize(18)
                    .SetBold()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(5));
                // ✅ Ajouter le sous titre
                document.Add(new Paragraph(eventName)
                    .SetFontSize(14)
                    .SetItalic()
                    .SetTextAlignment(TextAlignment.CENTER)
                    .SetMarginBottom(10));

                // ✅ Ajouter le tableau
                Table table = new Table(UnitValue.CreatePercentArray(dimensions)).UseAllAvailableWidth();
                table.AddHeaderCell("Nom").SetBold();
                table.AddHeaderCell("Email").SetBold();
                table.AddHeaderCell("Téléphone").SetBold();
                table.AddHeaderCell("Package").SetBold();
                if (f == 1)
                    table.AddHeaderCell("Arrivée").SetBold();

                foreach (var participant in participants)
                {
                    table.AddCell(participant.Name ?? string.Empty);
                    table.AddCell(participant.EmailAddress ?? string.Empty);
                    table.AddCell(participant.PhoneNumber ?? string.Empty);
                    table.AddCell(participant.Package ?? string.Empty);

                    if (f == 1)
                        table.AddCell(participant.ScannedDate?.ToString("dd MMM yyyy 'à' HH:mm",
                       new System.Globalization.CultureInfo("fr-FR"))
                       ?? string.Empty);
                }

                document.Add(table);

                // ✅ Ajouter la date de génération
                document.Add(new Paragraph($"\nGénéré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
                    .SetFontSize(10)
                    .SetTextAlignment(TextAlignment.RIGHT)
                    .SetItalic());

                document.Close();
                file = memoryStream.ToArray();

            }

            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(outputPath)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }

            return downloadUrl;
        }



        public async Task<string> GenerateEventStatisticPdf(
            string eventName, string date, int participantCount, int totalPlace,
            int totalAvaillablePlace, int totalScanner, double participationPercentage,
            double totalRevenue, double totalRevenuePercentage,
            string imagePath, List<EventStatResult>? stats)
        {
            var outputPath = $"{eventName}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_{DateTime.UtcNow:dd/MM/yyyy HH:mm:ss}_stats.pdf";
            string downloadUrl = "";

            //byte[]? file = null;
            //using (MemoryStream memoryStream = new MemoryStream())
            //{
            //    PdfWriter writer = new PdfWriter(memoryStream);
            //    PdfDocument pdf = new PdfDocument(writer);
            //    Document document = new Document(pdf);

            //    // ✅ Ajouter le logo
            //    string logoPath = "https://www.sunday-org.com/assets/img/logos/sunday-update-logo.png"; // Chemin vers le logo
            //    Image imageQrCode = scaleImage(logoPath, 250, 300);
            //    document.Add(imageQrCode);





            //    // ✅ Ajouter le titre
            //    document.Add(new Paragraph("Rapport de Statistiques")
            //        .SetFontSize(18)
            //        .SetBold()
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginBottom(5));
            //    // ✅ Ajouter le sous titre
            //    document.Add(new Paragraph(eventName)
            //        .SetFontSize(14)
            //        .SetItalic()
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginBottom(50));



            //    // Création d'un tableau pour structurer les informations générales et l'image
            //    Table mainTable = new Table(2).SetBorder(Border.NO_BORDER).UseAllAvailableWidth();

            //    Cell infoCell = new Cell().SetBorder(Border.NO_BORDER).SetVerticalAlignment(VerticalAlignment.MIDDLE)
            //                              .Add(new Paragraph("1. Informations Générales").SetBold())
            //                              .Add(new Paragraph("Nom de l'événement : " + eventName))
            //                              .Add(new Paragraph("Date de l'événement : " + date))
            //                              .Add(new Paragraph("\n2. Données de Billetterie").SetBold())
            //                              .Add(new Paragraph("Nombre total de places prévues à la vente : " + participantCount))
            //                              .Add(new Paragraph("Nombre total de places vendues : " + totalPlace))
            //                              .Add(new Paragraph("Nombre de places non vendues : " + totalAvaillablePlace));
            //    mainTable.AddCell(infoCell);

            //    if (imagePath.Length > 0)
            //    {
            //        Image eventImage = new Image(ImageDataFactory.Create(imagePath)).ScaleToFit(200, 200);
            //        Cell imageCell = new Cell().SetBorder(Border.NO_BORDER).Add(eventImage).SetTextAlignment(TextAlignment.RIGHT);
            //        mainTable.AddCell(imageCell);
            //    }
            //    else
            //    {
            //        mainTable.AddCell(new Cell()); // Cellule vide si pas d'image
            //    }

            //    document.Add(mainTable);

            //    // Détail des Ventes par Forfait
            //    document.Add(new Paragraph("\n3. Détail des Ventes par Forfait").SetBold());
            //    Table table = new Table(4);
            //    table.AddHeaderCell("Forfait").SetBold().SetTextAlignment(TextAlignment.CENTER);
            //    table.AddHeaderCell("Nombre de places vendues").SetBold().SetTextAlignment(TextAlignment.CENTER);
            //    table.AddHeaderCell("Prix unitaire").SetBold().SetTextAlignment(TextAlignment.CENTER);
            //    table.AddHeaderCell("Revenus hors commission").SetBold().SetTextAlignment(TextAlignment.CENTER);

            //    foreach (var item in stats ?? new())
            //    {
            //        table.AddCell(item.PackageName).SetTextAlignment(TextAlignment.CENTER);
            //        table.AddCell(item.TotalPlace + "").SetTextAlignment(TextAlignment.CENTER);
            //        table.AddCell("XAF " + item.UnitPrice).SetTextAlignment(TextAlignment.CENTER);
            //        table.AddCell("XAF " + item.TotalPrice).SetTextAlignment(TextAlignment.CENTER);
            //    }



            //    //table.AddCell("[Forfait 2]"); table.AddCell("[Nb places]"); table.AddCell("[Prix]"); table.AddCell("[Total]");
            //    //table.AddCell("[Forfait 3]"); table.AddCell("[Nb places]"); table.AddCell("[Prix]"); table.AddCell("[Total]");
            //    //table.AddCell("Total"); table.AddCell("Y"); table.AddCell(""); table.AddCell("[Montant total]");
            //    document.Add(table);

            //    // Participation Effective
            //    document.Add(new Paragraph("\n4. Participation Effective").SetBold());
            //    document.Add(new Paragraph("Nombre total de participants scannés à l’entrée : " + totalScanner));
            //    document.Add(new Paragraph("Taux de participation (par rapport aux ventes) : " + Formater.FormatPourcentage(participationPercentage)));

            //    // Revenus Générés
            //    document.Add(new Paragraph("\n5. Revenus Générés").SetBold());
            //    document.Add(new Paragraph("Total des revenus générés : XAF " + totalRevenue));
            //    document.Add(new Paragraph("Taux de remplissage de l’événement : " + Formater.FormatPourcentage(totalRevenuePercentage)));



            //    // ✅ Ajouter la date de génération

            //    document.Add(new Paragraph($"\nDocument généré par SUNDAY EVENTS le {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
            //        .SetFontSize(10)
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginTop(50)
            //        .SetItalic());

            //    document.Close();
            //    file = memoryStream.ToArray();

            //}

            //using (var memoryStream = new MemoryStream(file))
            //{
            //    // Construct FirebaseStorage with path to where you want to upload the file and put it there
            //    var task = new FirebaseStorage("sunday-80a20.appspot.com")
            //     .Child(outputPath)
            //     .PutAsync(memoryStream);

            //    // Track progress of the upload
            //    task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

            //    // Await the task to wait until upload is completed and get the download url
            //    downloadUrl = await task;
            //}

            return downloadUrl;
        }


        public async Task<string> GenerateEventStatisticV2Pdf(
            string eventName, string date, int participantCount, int totalPlace,
            int totalAvaillablePlace, int totalScanner, double participationPercentage,
            double totalRevenue, double totalRevenuePercentage,
            string imagePath, List<EventStatResult>? stats)
        {
            var outputPath = $"{eventName}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_{DateTime.UtcNow:dd/MM/yyyy HH:mm:ss}_stats.pdf";
            string downloadUrl = "";

            byte[]? file = null;

            var colors = new string[] { "#008BD4", "#1AD7F2", "#00254F", "#A2E580" };
            var textColors = new string[] { "#FFF", "#000", "#FFF", "#000" };


            var basePath = System.IO.Path.Combine(AppContext.BaseDirectory, "FileConverter", "RazorTemplates");
            var engine = new RazorLightEngineBuilder()
            .UseFileSystemProject(basePath)
            .UseMemoryCachingProvider()
            .Build();

            string resourcePath = $"Statistiques.cshtml";

            var sundayLogo = await ImageUrlToBase64.ConvertImage("https://www.sunday-org.com/assets/img/logos/sunday-update-logo.png");
            var eventImage = await ImageUrlToBase64.ConvertImage(imagePath ?? "https://www.sunday-org.com/assets/img/backgrounds/event.jpg");

            // TODO JDROUIN - temporaire pour aperçu
            /*
            stats.ForEach(x =>
            {
                if (x.PackageName == "Standard")
                {
                    x.TotalPlace = 38;
                    x.UnitPrice = 10000;
                    x.TotalPrice = x.TotalPlace * x.UnitPrice;
                }

                if (x.PackageName == "Premium")
                {
                    x.TotalPlace = 12;
                    x.UnitPrice = 25000;
                    x.TotalPrice = x.TotalPlace * x.UnitPrice;
                }
            });
            */

            stats = stats ?? new List<EventStatResult>();

            var placeSum = stats.Sum(x => x.TotalPlace);
            var priceSum = stats.Sum(x => x.TotalPrice);

            var model = new StatistiquesModel()
            {
                AllocatedPlaces = participantCount,
                Base64SundayLogo = sundayLogo,
                Base64EventImage = eventImage,
                EventTitle = eventName,
                EventDates = date,
                SoldPlaces = totalPlace,// + 38 + 12, // TODO JDROUIN - temporaire pour aperçu
                Chart1 = new PieChart()
                {
                    Title = "Répartition des forfaits",
                    Slices = new List<PieChart.PieChartSlice>()
                },
                Chart2 = new PieChart()
                {
                    Title = "Revenus par forfait",
                    Slices = new List<PieChart.PieChartSlice>()
                },
                ScannedPlaces = totalScanner,// + 52,// TODO JDROUIN - temporaire pour aperçu
                VentesForfaits = stats.Select(x => new VenteForfait()
                {
                    Name = x.PackageName ?? string.Empty,
                    UnitPrice = x.UnitPrice,
                    SoldPlaces = x.TotalPlace,
                    TotalPrice = x.TotalPrice
                }).ToList()

            };

            if (placeSum > 0)
            {
                int i = 0;
                foreach (var stat in stats)
                {
                    model.Chart1.Slices.Add(new PieChart.PieChartSlice()
                    {
                        Color = colors[i % colors.Length],
                        TextColor = textColors[i % textColors.Length],
                        Label = stat.PackageName,
                        Value = Math.Round((double)stat.TotalPlace / placeSum * 100, 1)
                    });
                    i++;
                }
            }

            if (priceSum > 0)
            {
                int i = 0;
                foreach (var stat in stats)
                {
                    model.Chart2.Slices.Add(new PieChart.PieChartSlice()
                    {
                        Color = colors[i % colors.Length],
                        TextColor = textColors[i % textColors.Length],
                        Label = stat.PackageName,
                        Value = Math.Round((double)stat.TotalPrice / priceSum * 100, 1)
                    });
                    i++;
                }
            }

            var result = await engine.CompileRenderAsync(resourcePath, model);

            file = _converter.Convert(new HtmlToPdfDocument()
            {
                GlobalSettings = { ColorMode = ColorMode.Color, Orientation = Orientation.Portrait, PaperSize = PaperKind.A4,

                Margins = new MarginSettings{Bottom=0,Left=0,Right=0,Top=0 } },
                Objects =
                {
                    new ObjectSettings()
                    {
                        HtmlContent = result,
                        WebSettings = { DefaultEncoding = "utf-8", LoadImages = true, EnableIntelligentShrinking = true },
                        LoadSettings= {BlockLocalFileAccess= false },

                    }
                }
            });

            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(outputPath)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }

            return downloadUrl;
        }


        public async Task<string> GenerateReservationEventQRCodePdf(string code, string name, string eventName)
        {
            var outputPath = $"{eventName.Replace(" ", "_")}_{Guid.NewGuid().ToString()
                .Replace("-", "").Substring(0, 6)}_reservation_code.pdf";
            string downloadUrl = "";
            byte[]? file = null;
            //using (MemoryStream memoryStream = new MemoryStream())
            //{
            //    PdfWriter writer = new PdfWriter(memoryStream);
            //    PdfDocument pdf = new PdfDocument(writer);
            //    Document document = new Document(pdf);

            //    // ✅ Ajouter le logo
            //    string logoPath = "https://www.sunday-org.com/assets/img/logos/sunday-update-logo.png"; // Chemin vers le logo
            //    Image image = scaleImage(logoPath, 250, 300);
            //    document.Add(image);

            //    // ✅ Ajouter le titre
            //    document.Add(new Paragraph($"Code de la réservation")
            //        .SetFontSize(18)
            //        .SetBold()
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginBottom(5)
            //        .SetMarginTop(20));
            //    // ✅ Ajouter le sous titre
            //    document.Add(new Paragraph(eventName)
            //        .SetFontSize(14)
            //        .SetItalic()
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginBottom(15));

            //    string encryptedCode = (name + "|" + code).Encrypt();
            //    // ✅ QR Code centré
            //    string qrCodeUrl = "https://api.qrserver.com/v1/create-qr-code/?data=" + encryptedCode + "&amp";
            //    Image qrCode = scaleImage(qrCodeUrl, 200, 200);
            //    qrCode.SetHorizontalAlignment(HorizontalAlignment.CENTER)
            //    .SetMarginTop(20)
            //    .SetMarginBottom(20);
            //    document.Add(qrCode);

            //    // ✅ Texte du code en dessous du QR
            //    document.Add(new Paragraph($"Code: {code}")
            //        .SetFontSize(12)
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetItalic());
            //    // ✅ Texte du code en dessous du QR
            //    document.Add(new Paragraph($"Nom: {name}")
            //        .SetFontSize(12)
            //        .SetTextAlignment(TextAlignment.CENTER)
            //        .SetMarginTop(5)
            //        .SetItalic());

            //    document.Add(new Paragraph($"Vous avez choisi le paiement en cash (espèces)\r\nPrésentez ce QR code à l’entrée pour valider votre billet.\r\nSi vous ne pouvez pas l’afficher, donnez votre code de réservation et votre nom au point de scan.\r\n")
            //        .SetFontSize(12)
            //        .SetWidth(250)
            //        .SetHorizontalAlignment(HorizontalAlignment.CENTER)
            //        .SetTextAlignment(TextAlignment.JUSTIFIED)
            //        .SetMarginTop(20)
            //        .SetItalic());






            //    // ✅ Footer : Date de génération
            //    int numberOfPages = pdf.GetNumberOfPages();
            //    for (int i = 1; i <= numberOfPages; i++)
            //    {
            //        Document footerDoc = new Document(pdf);
            //        Paragraph footer = new Paragraph($"Généré le : {DateTime.Now:dd/MM/yyyy HH:mm:ss}")
            //            .SetFontSize(10)
            //            .SetItalic()
            //            .SetTextAlignment(TextAlignment.RIGHT);
            //        float yPosition = 20;
            //        float xPosition = pdf.GetDefaultPageSize().GetWidth() - 40;
            //        Canvas canvas = new Canvas(pdf.GetPage(i), pdf.GetPage(i).GetPageSize());
            //        canvas.ShowTextAligned(footer, xPosition, yPosition, i, TextAlignment.RIGHT, VerticalAlignment.BOTTOM, 0);
            //        canvas.Close();
            //    }

            //    document.Close();
            //    file = memoryStream.ToArray();
            //}

            using (var memoryStream = new MemoryStream(file))
            {
                // Construct FirebaseStorage with path to where you want to upload the file and put it there
                var task = new FirebaseStorage("sunday-80a20.appspot.com")
                 .Child(outputPath)
                 .PutAsync(memoryStream);

                // Track progress of the upload
                task.Progress.ProgressChanged += (s, e) => Console.WriteLine($"Progress: {e.Percentage} %");

                // Await the task to wait until upload is completed and get the download url
                downloadUrl = await task;
            }

            return downloadUrl;
        }
    }
}

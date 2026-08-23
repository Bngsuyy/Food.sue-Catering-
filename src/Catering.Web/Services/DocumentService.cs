using Catering.Web.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Catering.Web.Services
{
    public class DocumentService
    {
        private readonly IWebHostEnvironment _env;

        public DocumentService(IWebHostEnvironment env)
        {
            _env = env;

            QuestPDF.Settings.License =
                LicenseType.Community;
        }

        public string GenerateReceiptPdf(Order order)
        {
            string folder = Path.Combine(
                _env.WebRootPath,
                "documents",
                "receipts");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string filePath =
                Path.Combine(
                folder,
                $"receipt_order_{order.Id}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                    .Text("Food.sue Receipt")
                    .FontSize(28)
                    .Bold();

                    page.Content()
                    .Column(col =>
                    {
                        col.Item()
                        .Text($"Order: {order.OrderNumber}");

                        col.Item()
                        .Text($"Customer: {order.User?.FullName}");

                        col.Item()
                        .Text($"Caterer: {order.CatererProfile?.BusinessName}");

                        col.Item()
                        .Text($"Date: {order.CreatedAt}");

                        int totalGuests = order.OrderItems?.Sum(i => i.GuestCount) ?? 0;
                        if (totalGuests > 0)
                        {
                            col.Item()
                            .Text($"Total Guests: {totalGuests}");
                        }

                        col.Item().PaddingTop(10).Text("Ordered Items:").Bold().Underline();

                        if (order.OrderItems != null)
                        {
                            foreach (var item in order.OrderItems)
                            {
                                col.Item().Text($"- {item.Quantity}x {item.MenuItemNameSnapshot} ({item.UnitPrice} ₺)");
                                
                                if (item.Customizations != null && item.Customizations.Any())
                                {
                                    foreach (var cust in item.Customizations)
                                    {
                                        string priceMod = cust.PriceModifierSnapshot > 0 ? $" (+{cust.PriceModifierSnapshot} ₺)" : "";
                                        col.Item().PaddingLeft(15).Text($"* {cust.OptionNameSnapshot}{priceMod}").FontSize(10);
                                    }
                                }
                            }
                        }

                        col.Item().PaddingTop(10)
                        .Text($"Total: {order.TotalPrice} ₺").Bold();
                    });

                    page.Footer()
                    .AlignCenter()
                    .Text("Food.sue Healthy Catering");
                });
            })
            .GeneratePdf(filePath);

            return filePath;
        }

        public string GenerateAgreementPdf(Order order)
        {
            string folder = Path.Combine(
                _env.WebRootPath,
                "documents",
                "agreements");

            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string filePath =
                Path.Combine(
                folder,
                $"agreement_order_{order.Id}.pdf");

            Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    page.Header()
                    .Text("Food.sue Agreement")
                    .FontSize(28)
                    .Bold();

                    page.Content()
                    .Text(
                    "Food.sue catering agreement between customer and caterer.");

                    page.Footer()
                    .AlignCenter()
                    .Text("Food.sue");
                });
            })
            .GeneratePdf(filePath);

            return filePath;
        }
    }
}
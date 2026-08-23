using System.Net;
using System.Net.Mail;
using System.Text;
using Catering.Web.Models;
using Microsoft.Extensions.Options;

namespace Catering.Web.Services
{
    public class EmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public void SendEmail(string toEmail, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(toEmail))
            {
                throw new ArgumentException("Recipient email is required.");
            }

            using var client = new SmtpClient(_settings.SmtpHost, _settings.SmtpPort)
            {
                Credentials = new NetworkCredential(
                    _settings.SenderEmail,
                    _settings.SenderPassword
                ),
                EnableSsl = _settings.EnableSsl
            };

            using var message = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(toEmail);

            client.Send(message);
        }

        public string BuildOrderEmailBody(Order order, bool forCaterer)
        {
            var sb = new StringBuilder();

            sb.Append("<div style='font-family:Arial,sans-serif;'>");
            sb.Append("<h2>Food.sue Order Confirmation</h2>");

            if (forCaterer)
            {
                sb.Append("<p>You have received a new order.</p>");
            }
            else
            {
                sb.Append("<p>Your order has been received successfully.</p>");
            }

            sb.Append("<hr />");

            sb.Append($"<p><strong>Order ID:</strong> #{order.Id}</p>");
            sb.Append($"<p><strong>Status:</strong> {order.Status}</p>");
            sb.Append($"<p><strong>Payment Status:</strong> {order.PaymentStatus}</p>");
            sb.Append($"<p><strong>Purchase Time:</strong> {order.CreatedAt:dd.MM.yyyy HH:mm}</p>");

            sb.Append("<hr />");

            sb.Append($"<p><strong>Customer:</strong> {order.User.FullName}</p>");
            sb.Append($"<p><strong>Customer Email:</strong> {order.User.Email}</p>");
            sb.Append($"<p><strong>Caterer:</strong> {order.CatererProfile.BusinessName}</p>");

            sb.Append("<hr />");

            sb.Append("<h3>Ordered Items</h3>");
            sb.Append("<table border='1' cellpadding='8' cellspacing='0' style='border-collapse:collapse;'>");
            sb.Append("<thead>");
            sb.Append("<tr>");
            sb.Append("<th>Item</th>");
            sb.Append("<th>Base Price</th>");
            sb.Append("<th>Customizations</th>");
            sb.Append("<th>Guests</th>");
            sb.Append("<th>Quantity</th>");
            sb.Append("<th>Subtotal</th>");
            sb.Append("</tr>");
            sb.Append("</thead>");
            sb.Append("<tbody>");

            foreach (var item in order.OrderItems)
            {
                sb.Append("<tr>");
                sb.Append($"<td>{item.MenuItemNameSnapshot}</td>");
                sb.Append($"<td>{item.UnitPrice} TL</td>");

                sb.Append("<td>");

                if (item.Customizations != null && item.Customizations.Any())
                {
                    sb.Append("<ul>");

                    foreach (var customization in item.Customizations)
                    {
                        sb.Append("<li>");
                        sb.Append(customization.OptionNameSnapshot);

                        if (customization.PriceModifierSnapshot != 0)
                        {
                            sb.Append($" (+{customization.PriceModifierSnapshot} TL)");
                        }

                        sb.Append("</li>");
                    }

                    sb.Append("</ul>");
                }
                else
                {
                    sb.Append("No customization");
                }

                sb.Append("</td>");

                sb.Append($"<td>{item.GuestCount}</td>");
                sb.Append($"<td>{item.Quantity}</td>");
                sb.Append($"<td>{item.Subtotal} TL</td>");
                sb.Append("</tr>");
            }

            sb.Append("</tbody>");
            sb.Append("</table>");

            sb.Append($"<h3>Total: {order.TotalPrice} TL</h3>");

            sb.Append("<hr />");
            sb.Append("<p>This email was generated automatically by Food.sue.</p>");
            sb.Append("</div>");

            return sb.ToString();
        }
    }
}
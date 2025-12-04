using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Resend;
using SendGrid;
using SendGrid.Helpers.Mail;
using SugarCreamly.Domain;
using SugarCreamly.Infrastructure.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using Twilio.TwiML.Messaging;

namespace SugarCreamly.Infrastructure.ExternalServices
{
    public class SendGridEmailClient
    {
        private readonly IResend _resend;
        private readonly string _from;

        public SendGridEmailClient(SendGridSettings settings)
        {
            _resend = ResendClient.Create(settings.ApiKey);
            _from = settings.FromEmail;
        }

        public async Task SendAsync(string to, string subject, string message)
        {
            var resp = await _resend.EmailSendAsync(new EmailMessage
            {
                From = _from,
                To = to,
                Subject = subject,
                HtmlBody = message
            });

            // La respuesta válida debe tener un GUID en Data
            if (resp == null || resp.Content == Guid.Empty)
                throw new Exception("Error al enviar email con Resend.");
        }
    }
}

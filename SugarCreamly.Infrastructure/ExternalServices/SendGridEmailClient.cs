using SendGrid;
using SendGrid.Helpers.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.ExternalServices
{
    public class SendGridEmailClient
    {
        private readonly string _apiKey;
        private readonly string _from;

        public SendGridEmailClient(string apiKey, string from)
        {
            _apiKey = apiKey;
            _from = from;
        }

        public async Task SendAsync(string to, string subject, string message)
        {
            var client = new SendGridClient(_apiKey);

            var mail = new SendGridMessage()
            {
                From = new EmailAddress(_from),
                Subject = subject,
                HtmlContent = message
            };

            mail.AddTo(to);

            await client.SendEmailAsync(mail);
        }
    }
}

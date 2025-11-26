using SugarCreamly.Infrastructure.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Messaging
{
    public interface IEmailProvider
    {
        Task SendEmailAsync(string to, string subject, string body);
    }
    public class EmailProvider: IEmailProvider
    {
        private readonly SendGridEmailClient _client;

        public EmailProvider(SendGridEmailClient client)
        {
            _client = client;
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            await _client.SendAsync(to, subject, body);
        }
    }
}

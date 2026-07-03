using Microsoft.Extensions.Configuration;
using Resend;
using SugarCreamly.Domain.Interfaces;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.ExternalServices
{
    public class ResendEmailProvider : IEmailProvider
    {
        private readonly ResendClient _client;
        private readonly string _from;

        public ResendEmailProvider(ResendClient client, IConfiguration config)
        {
            _client = client;
            _from = config["Resend:From"] ?? "onboarding@resend.dev";
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            await _client.EmailSendAsync(new EmailMessage
            {
                From = _from,
                To = to,
                Subject = subject,
                HtmlBody = message
            });
        }
    }
}

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using MongoDB.Driver;
using Resend;
using SendGrid.Helpers.Mail;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio;

namespace SugarCreamly.Domain.Services
{
    public class NotificationService : INotificationService
    {
        private readonly MongoDbContext _context;
        private readonly ResendClient _client;
        private readonly string _from;

        public NotificationService(ResendClient client, IConfiguration config)
        {
            _client = client;

            _from = config["Resend:From"];
            if (string.IsNullOrWhiteSpace(_from))
                throw new Exception("El campo 'From' no está configurado.");
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            var resp = await _client.EmailSendAsync(new EmailMessage
            {
                From = _from,
                To = to,
                Subject = subject,
                HtmlBody = message
            });

            if (resp?.Content == null)
                throw new Exception("Resend no devolvió un ID de mensaje.");
        }

        // ---------------- HISTORIAL ----------------
        public async Task<IEnumerable<NotificationLog>> GetSentNotificationsAsync()
        {
            return await _context.NotificationLogs
                .Find(_ => true)
                .SortByDescending(n => n.SentAt)
                .ToListAsync();
        }
    }
}

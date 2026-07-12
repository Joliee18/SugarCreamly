using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Microsoft.EntityFrameworkCore;
using Resend;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.Data;
using SugarCreamly.Infrastructure.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class NotificationService : INotificationService
    {
        private readonly SugarCreamlyDbContext _context;
        private readonly IEmailProvider _emailProvider;

        public NotificationService(SugarCreamlyDbContext context, IEmailProvider emailProvider)
        {
            _context = context;
            _emailProvider = emailProvider;
        }

        public async Task SendEmailAsync(string to, string subject, string message)
        {
            // Enviamos el correo usando el proveedor configurado
            await _emailProvider.SendEmailAsync(to, subject, message);

            // Guardamos registro en el historial
            var log = new NotificationLog
            {
                Channel = "Email",
                Destination = to,
                Message = message,
                SentAt = DateTime.UtcNow
            };
            await _context.NotificationLogs.AddAsync(log);
            await _context.SaveChangesAsync();
        }

        // ---------------- HISTORIAL ----------------
        public async Task<IEnumerable<NotificationLog>> GetSentNotificationsAsync()
        {
            return await _context.NotificationLogs
                .OrderByDescending(n => n.SentAt)
                .ToListAsync();
        }
    }
}

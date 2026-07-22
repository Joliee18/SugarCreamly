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
        private readonly ISmsProvider _smsProvider;
        private readonly IConfiguration _config;

        public NotificationService(SugarCreamlyDbContext context, IEmailProvider emailProvider, ISmsProvider smsProvider, IConfiguration config)
        {
            _context = context;
            _emailProvider = emailProvider;
            _smsProvider = smsProvider;
            _config = config;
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

        public async Task SendSmsAsync(string number, string message)
        {
            // Enviamos el SMS usando el proveedor configurado
            await _smsProvider.SendSmsAsync(number, message);

            // Guardamos registro en el historial
            var log = new NotificationLog
            {
                Channel = "SMS",
                Destination = number,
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

        public async Task SendAdminAlertAsync(string subject, string message)
        {
            var adminEmail = _config["NotificationSettings:AdminEmail"] ?? "admin@sugarcreamly.com";
            var adminPhone = _config["NotificationSettings:AdminPhone"] ?? "+521234567890";

            // Enviar alerta por correo
            try
            {
                await SendEmailAsync(adminEmail, subject, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ALERT ERROR] Error al enviar email de alerta: {ex.Message}");
            }

            // Enviar alerta por SMS
            try
            {
                await SendSmsAsync(adminPhone, message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ALERT ERROR] Error al enviar SMS de alerta: {ex.Message}");
            }
        }
    }
}

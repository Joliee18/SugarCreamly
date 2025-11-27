using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Services
{
    public class NotificationService:INotificationService
    {
        private readonly INotificationRepository _logRepo;
        private readonly System.Func<string, string, string, Task> _sendDelegate;

        // sendDelegate: (channel, dest, message) -> Task
        // Se inyecta desde Infrastructure (NotificationGateway)
        public NotificationService(INotificationRepository logRepo, System.Func<string, string, string, Task> sendDelegate)
        {
            _logRepo = logRepo;
            _sendDelegate = sendDelegate;
        }

        public async Task NotifyOrderStatusChangeAsync(Order order, string newStatus)
        {
            var message = $"Tu pedido {order.Id} cambió a: {newStatus}.";
            // Enviar Email si existe
            if (!string.IsNullOrEmpty(order.CustomerEmail))
            {
                await SendEmailAsync(order.CustomerEmail, $"Pedido {order.Id} — {newStatus}", message);
            }

            //// Enviar SMS si existe
            //if (!string.IsNullOrEmpty(order.CustomerPhone))
            //{
            //    await SendSmsAsync(order.CustomerPhone, message);
            //}
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            await _sendDelegate("email", to, $"{subject}\n{body}");
            await _logRepo.CreateAsync(new NotificationLog { Channel = "Email", Destination = to, Message = body });
        }
         public async Task<List<NotificationLog>> GetSentNotificationsAsync()
                {
                    return await _logRepo.GetAllAsync();
                }
        //public async Task SendSmsAsync(string phone, string message)
        //{
        //    await _sendDelegate("sms", phone, message);
        //    await _logRepo.CreateAsync(new NotificationLog { Channel = "SMS", Destination = phone, Message = message });
        //}
       


    }
}

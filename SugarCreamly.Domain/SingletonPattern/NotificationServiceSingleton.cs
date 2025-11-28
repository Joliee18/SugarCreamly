using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.SingletonPattern
{
    public sealed class NotificationServiceSingleton:INotificationService
    {
        private static readonly Lazy<NotificationServiceSingleton> _instance = new(() => new NotificationServiceSingleton());

        public static NotificationServiceSingleton Instance => _instance.Value;

        // En este ejemplo mantenemos internamente un delegate para enviar (se inyecta por Set)
        private Action<string, string, string>? _sendAction;

        private NotificationServiceSingleton() { }
        #region Datos de Prueba
        //public void ConfigureSender(Action<string, string, string> sendAction)
        //{
        //    _sendAction = sendAction ?? throw new ArgumentNullException(nameof(sendAction));
        //}

        //public void SendEmail(string to, string subject, string body)
        //{
        //    _sendAction?.Invoke("email", to, $"{subject}\n{body}");
        //}

        //public void SendSms(string phone, string message)
        //{
        //    _sendAction?.Invoke("sms", phone, message);
        //}
        #endregion
        public async Task SendEmailAsync(string to, string subject, string message)
        {
            // Aquí NO se envía nada, solo coordinamos (el envío real lo hace Infrastructure)
            Console.WriteLine($"[EMAIL] To: {to} | Subject: {subject} | Message: {message}");

            await Task.CompletedTask;
        }

        //public async Task SendSmsAsync(string phoneNumber, string message)
        //{
        //    Console.WriteLine($"[SMS] To: {phoneNumber} | Message: {message}");

        //    await Task.CompletedTask;
        //}

        public async Task NotifyOrderStatusChangeAsync(Order order, string newStatus)
        {
            string emailMsg = $"Tu pedido {order.Id} cambió a estado: {newStatus}";
            string smsMsg = $"Pedido {order.Id}: {newStatus}";

            if (!string.IsNullOrWhiteSpace(order.CustomerEmail))
                await SendEmailAsync(order.CustomerEmail, "Actualización de Pedido", emailMsg);

            //if (!string.IsNullOrWhiteSpace(order.CustomerPhone))
            //    await SendSmsAsync(order.CustomerPhone, smsMsg);

            await Task.CompletedTask;
        }

        public Task<List<NotificationLog>> GetSentNotificationsAsync()
        {
            // Retorna una lista vacía si este singleton no maneja logs
            return Task.FromResult(new List<NotificationLog>());
        }

    }
}

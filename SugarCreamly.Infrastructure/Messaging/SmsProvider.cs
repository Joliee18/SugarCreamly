using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Infrastructure.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Messaging
{   
    public class SmsProvider:ISmsProvider
    {
        //private readonly TwilioSmsClient _client;

        //public SmsProvider(TwilioSmsClient client)
        //{
        //    _client = client;
        //}

        //public Task SendSmsAsync(string number, string message)
        //{
        //    Console.WriteLine($"[SMS MOCK] To: {number} — {message}");
        //    return Task.CompletedTask;
        //}
    }
}

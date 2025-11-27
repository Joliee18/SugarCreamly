using SugarCreamly.Infrastructure.ExternalServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Messaging
{
    public interface ISmsProvider
    {
        Task SendSmsAsync(string number, string message);
    }
    public class SmsProvider
    {
        private readonly TwilioSmsClient _client;

        public SmsProvider(TwilioSmsClient client)
        {
            _client = client;
        }

        public async Task SendSmsAsync(string number, string message)
        {
            await _client.SendAsync(number, message);
        }
    }
}

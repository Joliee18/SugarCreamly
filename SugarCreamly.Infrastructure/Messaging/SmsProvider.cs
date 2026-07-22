using Microsoft.Extensions.Configuration;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace SugarCreamly.Infrastructure.Messaging
{   
    public class SmsProvider : ISmsProvider
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _fromNumber;

        public SmsProvider(IConfiguration config)
        {
            _accountSid = config["Twilio:AccountSid"] ?? "ACmockedxxxxxxxxxxxxxxxxxxxxxxxx";
            _authToken = config["Twilio:AuthToken"] ?? "mockedxxxxxxxxxxxxxxxxxxxxxxxx";
            _fromNumber = config["Twilio:FromNumber"] ?? "+15005550006";
        }

        public async Task SendSmsAsync(string number, string message)
        {
            try
            {
                if (string.IsNullOrEmpty(_accountSid) || _accountSid.StartsWith("ACmocked"))
                {
                    Console.WriteLine($"[SMS MOCK (Twilio not configured)] To: {number} — {message}");
                    return;
                }

                TwilioClient.Init(_accountSid, _authToken);

                var messageOptions = new CreateMessageOptions(new PhoneNumber(number))
                {
                    From = new PhoneNumber(_fromNumber),
                    Body = message
                };

                await MessageResource.CreateAsync(messageOptions);
                Console.WriteLine($"[SMS Twilio] Sent successfully to {number}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SMS Twilio Error] Failed to send to {number}: {ex.Message}");
            }
        }
    }
}

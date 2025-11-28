using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Twilio;
using Twilio.Rest.Api.V2010.Account;

namespace SugarCreamly.Infrastructure.ExternalServices
{
    public class TwilioSmsClient
    {
        //private readonly string _accountSid;
        //private readonly string _authToken;
        //private readonly string _fromNumber;

        //public TwilioSmsClient(string accountSid, string authToken, string fromNumber)
        //{
        //    _accountSid = accountSid;
        //    _authToken = authToken;
        //    _fromNumber = fromNumber;

        //    TwilioClient.Init(_accountSid, _authToken);
        //}

        //public async Task SendAsync(string to, string message)
        //{
        //    await MessageResource.CreateAsync(
        //        body: message,
        //        from: new Twilio.Types.PhoneNumber(_fromNumber),
        //        to: new Twilio.Types.PhoneNumber(to)
        //    );
        //}
    }
}

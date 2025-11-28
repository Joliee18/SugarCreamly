using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IEmailProvider
    {
        Task SendEmailAsync(string to, string subject, string message);
    }
}

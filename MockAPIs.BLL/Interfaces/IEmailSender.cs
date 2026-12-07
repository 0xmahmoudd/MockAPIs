using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockAPIs.BLL.Interfaces
{
    public record EmailTaskPayload(string To, string Subject, string HtmlBody);
    public interface IEmailSender
    {
        Task SendAsync(EmailTaskPayload payload, CancellationToken cancellation = default);
    }
}
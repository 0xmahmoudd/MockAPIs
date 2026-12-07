using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockAPIs.BLL.Interfaces
{
    public interface IEmailSender
    {
        Task SendAsync(EmailTaskPayload payload, CancellationToken cancellation = default);
    }
}
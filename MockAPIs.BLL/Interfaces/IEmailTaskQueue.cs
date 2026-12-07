using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MockAPIs.BLL.Interfaces
{
    public record EmailTaskPayload(string To, string Subject, string HtmlBody);
    public interface IEmailTaskQueue
    {
        void Enqueue(EmailTaskPayload payload);
        IAsyncEnumerable<EmailTaskPayload> ReadAllAsync(CancellationToken cancellation);
    }
}
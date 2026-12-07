using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MockAPIs.BLL.Interfaces;
using System.Threading.Channels;

namespace MockAPIs.API.Workers
{
    public class EmailTaskQueue : IEmailTaskQueue
    {

        private readonly Channel<EmailTaskPayload> channel;

        public EmailTaskQueue()
        {
            channel = Channel.CreateUnbounded<EmailTaskPayload>();
        }
        public void Enqueue(EmailTaskPayload payload)
        {
            channel.Writer.TryWrite(payload);
        }

        public IAsyncEnumerable<EmailTaskPayload> ReadAllAsync(CancellationToken cancellation)
        {
            return channel.Reader.ReadAllAsync(cancellation);
        }
    }
}
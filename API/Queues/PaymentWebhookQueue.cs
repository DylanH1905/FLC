using BusinessObjects.Common;
using System.Threading.Channels;

namespace API.Queues
{
    public class PaymentWebhookQueue : IPaymentWebhookQueue
    {
        private readonly Channel<PayOSWebhookData> _queue;

        public PaymentWebhookQueue()
        {
            _queue = Channel.CreateUnbounded<PayOSWebhookData>(
                new UnboundedChannelOptions
                {
                    SingleReader = true,
                    SingleWriter = false
                }
            );
        }

        public async ValueTask EnqueueAsync(
            PayOSWebhookData webhook,
            CancellationToken cancellationToken = default)
        {
            await _queue.Writer.WriteAsync(
                webhook,
                cancellationToken
            );
        }

        public async ValueTask<PayOSWebhookData> DequeueAsync(
            CancellationToken cancellationToken = default)
        {
            return await _queue.Reader.ReadAsync(
                cancellationToken
            );
        }
    }
}

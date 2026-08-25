using BusinessObjects.Common;

namespace API.Queues
{
    public interface IPaymentWebhookQueue
    {
        ValueTask EnqueueAsync(
            PayOSWebhookData webhook,
            CancellationToken cancellationToken = default
        );

        ValueTask<PayOSWebhookData> DequeueAsync(
            CancellationToken cancellationToken = default
        );
    }
}

using BusinessObjects.Common;

namespace API.Services.Payment
{
    public interface IPaymentWebhookService
    {
        Task ProcessAsync(
            PayOSWebhookData webhook,
            CancellationToken cancellationToken = default
        );
    }
}

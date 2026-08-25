using BusinessObjects;
using BusinessObjects.Common;
using BusinessObjects.Enums;
using Microsoft.EntityFrameworkCore;

namespace API.Services.Payment
{
    public class PaymentWebhookService : IPaymentWebhookService
    {
        private readonly AppDbContext _context;
        private readonly ILogger<PaymentWebhookService> _logger;

        public PaymentWebhookService(
            AppDbContext context,
            ILogger<PaymentWebhookService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task ProcessAsync(
            PayOSWebhookData webhook,
            CancellationToken cancellationToken = default)
        {
            var transactionCode =
                $"TOPUP-{webhook.orderCode}";

            var payment = await _context.Payments
                .FirstOrDefaultAsync(
                    x => x.TransactionCode == transactionCode,
                    cancellationToken
                );

            if (payment == null)
            {
                _logger.LogWarning(
                    "Payment not found. OrderCode: {OrderCode}",
                    webhook.orderCode
                );

                return;
            }

            // Idempotency
            if (payment.Status == PaymentStatus.PAID)
            {
                _logger.LogInformation(
                    "Payment already processed. OrderCode: {OrderCode}",
                    webhook.orderCode
                );

                return;
            }

            payment.Status = webhook.code == "00"
                ? PaymentStatus.PAID
                : PaymentStatus.FAILED;

            if (webhook.code == "00")
            {
                payment.PaidAt = DateTime.UtcNow;

                // TODO:
                // Update wallet
                // Create transaction
                // Send notification
            }

            await _context.SaveChangesAsync(
                cancellationToken
            );

            _logger.LogInformation(
                "Payment processed successfully. " +
                "OrderCode: {OrderCode}, Status: {Status}",
                webhook.orderCode,
                payment.Status
            );
        }
    }
}

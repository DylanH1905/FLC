using API.Queues;
using BusinessObjects;
using BusinessObjects.Enums;
using BusinessObjects.Models;
using Humanizer;
using Microsoft.EntityFrameworkCore;

namespace API.Workers
{
    public class PaymentWebhookWorker : BackgroundService
    {
        private readonly IPaymentWebhookQueue _queue;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<PaymentWebhookWorker> _logger;

        public PaymentWebhookWorker(IPaymentWebhookQueue queue, IServiceScopeFactory scopeFactory, ILogger<PaymentWebhookWorker> logger)
        {
            _queue = queue;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("PaymentWebhookWorker started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    var webhook = await _queue.DequeueAsync(stoppingToken);

                    _logger.LogInformation("Processing PayOS webhook. OrderCode: {OrderCode}", webhook.orderCode);

                    using var scope =
                        _scopeFactory.CreateScope();

                    var context = scope.ServiceProvider
                        .GetRequiredService<AppDbContext>();

                    await using var dbTransaction =
                        await context.Database.BeginTransactionAsync(stoppingToken);

                    try
                    {
                        var payment = await context.Payments
                            .Include(p => p.User)
                            .ThenInclude(u => u.Wallet)
                            .FirstOrDefaultAsync(
                                p => p.OrderCode == webhook.orderCode,
                                stoppingToken
                            );

                        if (payment == null)
                        {
                            _logger.LogWarning("Payment not found. OrderCode: {OrderCode}", webhook.orderCode);

                            await dbTransaction.RollbackAsync(stoppingToken);

                            continue;
                        }

                        if (payment.Status == PaymentStatus.PAID)
                        {
                            _logger.LogInformation("Payment already processed. OrderCode: {OrderCode}", webhook.orderCode);

                            await dbTransaction.RollbackAsync(stoppingToken);

                            continue;
                        }

                        if (webhook.code != "00")
                        {
                            payment.Status = PaymentStatus.FAILED;

                            await context.SaveChangesAsync(stoppingToken);

                            await dbTransaction.CommitAsync(stoppingToken);

                            _logger.LogInformation("Payment failed. OrderCode: {OrderCode}", webhook.orderCode);

                            continue;
                        }

                        if (payment.User?.Wallet == null)
                        {
                            throw new InvalidOperationException(
                                $"Wallet not found for PaymentId: {payment.Id}"
                            );
                        }

                        var wallet = payment.User.Wallet;

                        payment.Status = PaymentStatus.PAID;
                        payment.PaidAt = DateTime.UtcNow;

                        wallet.Balance += payment.Amount;

                        var transaction = new Transaction
                        {
                            Amount = payment.Amount,
                            Description = "Topup Transaction",
                            TransactionCode = payment.TransactionCode,
                            Type = TransactionType.TOPUP,
                            WalletId = wallet.Id,
                            BalanceAfter = wallet.Balance,
                        };

                        context.Transactions.Add(transaction);
                        context.Notifications.Add(new Notification
                        {
                            AccountId = payment.User.Id,
                            Content = $"Tai khoan {payment.User.FullName} +{payment.Amount:N0} VND.\nLy do: {transaction.Description ?? "Khong co mo ta"}.\nSo du hien tai: {payment.User.Wallet.Balance:N0} VND."
                        });

                        await context.SaveChangesAsync(stoppingToken);

                        await dbTransaction.CommitAsync(stoppingToken);

                        _logger.LogInformation(
                            "Payment processed successfully. " +
                            "OrderCode: {OrderCode}, " +
                            "Amount: {Amount}, " +
                            "WalletId: {WalletId}, " +
                            "NewBalance: {Balance}",
                            webhook.orderCode,
                            payment.Amount,
                            wallet.Id,
                            wallet.Balance
                        );
                    }
                    catch
                    {
                        await dbTransaction.RollbackAsync(
                            stoppingToken
                        );

                        throw;
                    }
                }
                catch (OperationCanceledException)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing PayOS webhook");
                }
            }

            _logger.LogInformation("PaymentWebhookWorker stopped");
        }
    }
}

using API.Hubs;
using BusinessObjects.Models;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace API.Services
{
    public class NotificationSaveChangesInterceptor : SaveChangesInterceptor
    {
        private readonly IHubContext<NotificationHub> _hubContext;
        private List<Notification> _pendingNotifications = [];

        public NotificationSaveChangesInterceptor(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            _pendingNotifications = eventData.Context?.ChangeTracker
                .Entries<Notification>()
                .Where(entry => entry.State == EntityState.Added)
                .Select(entry => entry.Entity)
                .ToList() ?? [];

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }

        public override async ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            var notifications = _pendingNotifications;
            _pendingNotifications = [];

            foreach (var notification in notifications)
            {
                await _hubContext.Clients.User(notification.AccountId.ToString())
                    .SendAsync("ReceiveNotification", notification, cancellationToken);
            }

            return await base.SavedChangesAsync(eventData, result, cancellationToken);
        }
    }
}
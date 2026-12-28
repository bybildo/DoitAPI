using Application.DTOs.Notification.Requests;
using Application.Interfaces.Repositories;
using Azure.Core;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly AppDbContext _context;

        public NotificationRepository(AppDbContext context)
        {
            _context = context;
        }

        public Task<Notification?> GetUnreadByGroupKeyAsync(long userId, string groupKey, CancellationToken ct = default)
        {
            return _context.Notifications.FirstOrDefaultAsync(n => n.UserId == userId && !n.IsRead && n.GroupKey == groupKey, ct);
        }

        public async Task AddAsync(Notification notification, CancellationToken ct = default)
        {
            await _context.Notifications.AddAsync(notification, ct);
        }

        public async Task<List<(Notification Notification, bool IsRead)>> GetUserNotificationsAsync(long userId, GetMyNotificationRequest request, CancellationToken ct)
        {
            var query =
                from n in _context.Notifications
                join nr in _context.NotificationReads.Where(r => r.UserId == userId)
                    on n.Id equals nr.NotificationId into reads
                from nr in reads.DefaultIfEmpty()
                where (n.UserId == userId) || (n.UserId == null && (nr == null || !nr.IsDeleted))
                select new
                {
                    Notification = n,
                    IsRead = n.UserId != null ? n.IsRead : (nr != null && nr.IsRead)
                };

            if (request.UnreadOnly)
            {
                query = query.Where(x => !x.IsRead);
            }

            var items = await query
                .OrderByDescending(x => x.Notification.CreatedAt)
                .Skip(request.Skip)
                .Take(request.Take)
                .ToListAsync(ct);

            return items.Select(x => (x.Notification, x.IsRead)).ToList();
        }

        public Task<int> GetUnreadCountAsync(long userId, CancellationToken ct = default)
        {
            return (
                from n in _context.Notifications
                join nr in _context.NotificationReads.Where(r => r.UserId == userId)
                    on n.Id equals nr.NotificationId into reads
                from nr in reads.DefaultIfEmpty()
                where (n.UserId == userId && !n.IsRead)
                   || (n.UserId == null && (nr == null || (!nr.IsRead && !nr.IsDeleted)))
                select n.Id
            ).CountAsync(ct);
        }

        public async Task<Notification?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id, ct);
        }

        public async Task<NotificationRead?> GetGlobalReadAsync(long userId, long notificationId, CancellationToken ct = default)
        {
            return await _context.NotificationReads.FirstOrDefaultAsync(r => r.UserId == userId && r.NotificationId == notificationId, ct);
        }

        public async Task AddGlobalReadAsync(NotificationRead read, CancellationToken ct = default)
        {
            await _context.NotificationReads.AddAsync(read, ct);
        }

        public async Task Remove(Notification notification, CancellationToken ct)
        {
            _context.Notifications.Remove(notification);
        }
    }
}
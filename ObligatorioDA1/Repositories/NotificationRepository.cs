using Microsoft.EntityFrameworkCore;

namespace Repositories;
using Domain;

public class NotificationRepository
{
    private SqlContext _context;

    public NotificationRepository(SqlContext context)
    {
        _context = context;
    }
    public void Clear()
    {
        _context.Notifications.RemoveRange(_context.Notifications);
        Save();
    }
    public void Add(Notification notification)
    {
        _context.Notifications.Add(notification);
        Save();
    }
    public List<Notification> GetAll()
    {
        return _context.Notifications.ToList();
    }
    public void Save()
    {
        _context.SaveChanges();
    }
    public List<Notification> GetNotificationsByUserMail(String mail)
    {
        return _context.Notifications
            .Include(n => n.User)
            .Where(n => n.User.Mail == mail && !n.IsRead)
            .ToList();
    }
    public void MarkAsRead(int notificationId)
    {
        var notification = _context.Notifications.FirstOrDefault(n => n.Id == notificationId);
        if (notification == null)
            throw new ArgumentException("La notificación no existe");

        notification.MarkAsRead();

        _context.SaveChanges();
    }
}
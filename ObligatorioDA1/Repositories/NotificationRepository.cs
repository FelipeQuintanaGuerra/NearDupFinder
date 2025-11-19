namespace Repositories;
using Domain;

public class NotificationRepository
{
    private static List<Notification> _notifications = new();
    
    public void Clear()
    {
        _notifications.Clear();
    }
    public void Add(Notification notification)
    {
        _notifications.Add(notification);
    }

    public List<Notification> GetAll()
    {
        return _notifications;
    }
}
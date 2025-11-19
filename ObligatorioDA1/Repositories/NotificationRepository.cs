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
}
using Domain;

namespace DTOs;

public class NotificationDTO
{
    public User User { get; set; }
    public string Message { get; set; }
    public Boolean IsRead { get; set; }
}
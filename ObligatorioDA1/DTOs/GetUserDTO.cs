using Domain;

namespace DTOs;

public class GetUserDTO
{
    public string Name {get; set;}
    public string Surname {get; set;}
    public string Mail {get; set;}
    public DateTime BirthDate {get; set;}
    public string Password {get; set;}
    public bool IsAdmin {get; set;}
    public bool IsReviewer { get; set; }
    public bool IsOperator { get; set; }
    public List<Notification> Notifications { get; set; }

    public static GetUserDTO FromEntity(User user)
    {
        return new GetUserDTO
        {
            Name = user.Name,
            Surname = user.Surname,
            Mail = user.Mail,
            BirthDate = user.BirthDate,
            IsAdmin = user.IsAdmin,
            IsReviewer = user.IsReviewer,
            IsOperator = user.IsOperator,
            Notifications = user.Notifications
        };
    }
}
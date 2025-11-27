namespace Domain;


public class Notification
{
    public int Id { get; private set; }
    public User User { get; set; }
    public String Message { get; set; }
    public Boolean IsRead { get; set; } = false;

    private Notification()
    {
    }

    public Notification(User user, String message)
    {
        if(user == null!)
            throw new ArgumentNullException("El usuario no existe");

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentNullException("El mensaje no puede ser vacio");
        
        User = user;
        Message = message;
    
    }
    
    public void MarkAsRead()
    {
        IsRead = true;
    }

}
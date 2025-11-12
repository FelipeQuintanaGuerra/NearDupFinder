namespace Domain;

public class Notification
{
    public User _usuario { get; set; }
    public String _message { get; set; }
    public Boolean _read { get; set; } = false;

}
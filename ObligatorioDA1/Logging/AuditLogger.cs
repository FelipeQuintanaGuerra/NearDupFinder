namespace Logging;

public class AuditLogger
{
    private readonly List<string> _logs = new List<string>();
    
    public AuditLogger(UserProvider userProvider)
    {
        if (userProvider == null)
        {
            throw new ArgumentNullException(nameof(userProvider),"User provider must not be null");
        }
    }

    public void Log(string action,string affectedEntity)
    {
        string entry = action + " - " + affectedEntity;
        _logs.Add(entry);
    }

    public List<string> GetLogs()
    {
        return _logs;
    }
}
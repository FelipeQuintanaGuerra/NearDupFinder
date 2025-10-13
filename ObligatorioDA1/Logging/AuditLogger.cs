namespace Logging;

public class AuditLogger
{
    public AuditLogger(UserProvider userProvider)
    {
        if (userProvider == null)
        {
            throw new ArgumentNullException(nameof(userProvider),"User provider must not be null");
        }
    }

    public List<string> GetLogs()
    {
        return new List<string>();
    }
}
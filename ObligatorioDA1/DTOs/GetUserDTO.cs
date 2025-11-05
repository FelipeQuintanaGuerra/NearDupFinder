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
}
namespace WebApiApplication.Models;

public class User
{
    public required Guid Id { get; set; }
    public required string Login { get; set; }
}

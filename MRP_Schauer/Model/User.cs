namespace MRP_Schauer.Model;

internal sealed class User
{
    public Guid UserId{ get; set; }
    public string Username { get; set; }
    public string PasswordHash{ get; set; }

    public User(string username)
    {
        this.Username = username;
        UserId = Guid.NewGuid();
    }
    
    public User(){}
}
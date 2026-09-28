namespace MRP_Schauer.Model;

internal class User
{
    private Guid _userId;
    private string _username;
    private string _passwordHash;

    public User(string username, string password)
    {
        this._username = username;
        //Insert Hash Function here later
        this._passwordHash = password;
        _userId = Guid.NewGuid();
    }

    public Guid GetUserId()
    {
        return _userId;
    }

    public string GetUsername()
    {
        return _username;
    }

    public string GetPasswordHash()
    {
        return _passwordHash;
    }
}
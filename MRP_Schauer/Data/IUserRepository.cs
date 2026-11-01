namespace MRP_Schauer.Data;

using Model;
 
internal interface IUserRepository
{
    internal User? FetchUserById(Guid userId);
    internal User? FetchUserByUsername(string username);
    internal IReadOnlyList<User> GetAllUsers();
    internal bool UsernameExists(string username);
    internal Guid CreateUser(User user);
    internal bool UpdateUser(User user);
    internal bool DeleteUser(Guid userId);
}
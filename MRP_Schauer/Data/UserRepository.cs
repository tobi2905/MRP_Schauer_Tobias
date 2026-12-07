using Microsoft.EntityFrameworkCore;

namespace MRP_Schauer.Data;

using Model;

internal sealed class UserRepository : IUserRepository
{
    public User? FetchUserById(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Users.FirstOrDefault(u => u.UserId == userId);
    }

    public User? FetchUserByUsername(string username)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Users.FirstOrDefault(u => u.Username == username); //case sensitive
    }

    public IReadOnlyList<User> GetAllUsers()
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Users.AsNoTracking().ToList();
    }

    public bool UsernameExists(string username)
    {
        using MrpDbContext db = new MrpDbContext();
        return db.Users.Any(u => u.Username == username);
    }

    public Guid CreateUser(User user)
    {
        //password already hashed in business logic
        using MrpDbContext db = new MrpDbContext();
        db.Users.Add(user);
        db.SaveChanges();  

        return user.UserId;
    }

    public bool UpdateUser(User user)
    {
        using MrpDbContext db = new MrpDbContext();

        User? existingUser = db.Users.FirstOrDefault(u => u.UserId == user.UserId);
        if (existingUser == null)
        {
            return false;
        }

        existingUser.Username = user.Username;
        existingUser.PasswordHash = user.PasswordHash;

        db.SaveChanges();
        return true;
    }

    public bool DeleteUser(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();

        User? user = db.Users.FirstOrDefault(u => u.UserId == userId);
        if (user == null)
        {
            return false;
        }

        //also removes all media and ratings by user (on delete cascade)
        db.Users.Remove(user);
        db.SaveChanges();
        return true;
    }
}
using Microsoft.EntityFrameworkCore;

namespace MRP_Schauer.Data;

using Model;

internal sealed class TokenRepository : ITokenRepository
{
    public void CreateToken(Token token)
    {
        using MrpDbContext db = new MrpDbContext();
        db.Tokens.Add(token);
        
        db.SaveChanges();
    }
    
    public Guid? FetchUserIdByToken(string tokenValue)
    {
        using MrpDbContext db = new MrpDbContext();

        Token? token = db.Tokens.FirstOrDefault(t => t.Value == tokenValue && t.ExpiresAt > DateTime.Now);

        if (token == null)
        {
            return null;
        }

        return token.UserId;
    }

    public bool DeleteToken(string tokenValue)
    {
        using MrpDbContext db = new MrpDbContext();

        Token? token = db.Tokens.FirstOrDefault(t => t.Value == tokenValue);
        if (token == null)
        {
            return false;
        }

        db.Tokens.Remove(token);
        db.SaveChanges();
        return true;
    }
    
    public void DeleteTokensOfUser(Guid userId)
    {
        using MrpDbContext db = new MrpDbContext();

        List<Token> tokens = db.Tokens.Where(t => t.UserId == userId).ToList();
        db.Tokens.RemoveRange(tokens);
        db.SaveChanges();
    }
}
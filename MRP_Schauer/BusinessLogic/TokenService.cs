using System.Security.Cryptography;
using MRP_Schauer.Data;
using MRP_Schauer.Model;

namespace MRP_Schauer.BusinessLogic;

internal sealed class TokenService
{
    private const int TokenLifetimeHours = 24 * 7;

    private readonly ITokenRepository _tokenAccess;

    public TokenService(ITokenRepository tokenRepository)
    {
        _tokenAccess = tokenRepository;
    }

    public string IssueToken(Guid userId)
    {
        Token token = new Token();
        token.Value = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        token.UserId = userId;
        token.CreatedAt = DateTime.Now;
        token.ExpiresAt = DateTime.Now.AddHours(TokenLifetimeHours);

        _tokenAccess.CreateToken(token);

        return token.Value;
    }

    public Guid? ResolveUserId(string tokenValue)
    {
        return _tokenAccess.FetchUserIdByToken(tokenValue);
    }

    public bool Revoke(string tokenValue)
    {
        return _tokenAccess.DeleteToken(tokenValue);
    }

    public void RevokeAllOfUser(Guid userId)
    {
        _tokenAccess.DeleteTokensOfUser(userId);
    }
}
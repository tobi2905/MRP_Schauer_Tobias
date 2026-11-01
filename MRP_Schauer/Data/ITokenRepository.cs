namespace MRP_Schauer.Data;
using Model;
 
internal interface ITokenRepository
{
    internal void CreateToken(Token token);
    internal Guid? FetchUserIdByToken(string tokenValue);
    internal bool DeleteToken(string tokenValue);
    internal void DeleteTokensOfUser(Guid userId);
}
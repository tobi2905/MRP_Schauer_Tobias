namespace MRP_Schauer.Model;

internal class Token
{
    public string Value { get; set; }
    public Guid UserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
}
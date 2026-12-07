namespace MRP_Schauer.Model;

internal sealed class Favorite
{
    public Guid UserId { get; set; }
    public Guid MediaId { get; set; }
    public DateTime CreatedAt { get; set; }
}
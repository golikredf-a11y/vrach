public class BlackToken
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Token { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

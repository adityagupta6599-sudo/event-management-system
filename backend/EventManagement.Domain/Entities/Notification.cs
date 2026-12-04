namespace EventManagement.Domain.Entities;
public sealed class Notification
{
    private Notification() { }
    public Notification(string userId, string type, string message) { UserId = userId; Type = type; Message = message; CreatedAt = DateTime.UtcNow; }
    public int Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public string Type { get; private set; } = string.Empty;
    public string Message { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; }
    public bool IsSent { get; private set; }
    public void MarkSent() => IsSent = true;
}

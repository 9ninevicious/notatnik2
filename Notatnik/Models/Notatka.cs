namespace Notatnik.Models;

/// <summary>
/// Reprezentuje pojedynczą notatkę zapisywaną lokalnie w pliku JSON.
/// </summary>
public sealed class Notatka
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

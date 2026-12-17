namespace Notatnik.Core.Models;

/// <summary>
/// Reprezentuje pojedynczą notatkę z trwałą tożsamością oraz datami utworzenia i zmiany.
/// </summary>
public sealed class Note
{
    public Note(Guid id, string title, string content, DateTime createdAt, DateTime updatedAt)
    {
        Id = id;
        Title = title;
        Content = content;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public Guid Id { get; }

    public string Title { get; set; }

    public string Content { get; set; }

    public DateTime CreatedAt { get; }

    public DateTime UpdatedAt { get; set; }
}

namespace App.Notes.Domain.Entities;
public class Note
{
    private Note() { }

    public Note(string title, string? content)
    {
        Update(title, content);
        Favorite = false;
    }


    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; private set; } = string.Empty;
    public string? Content { get; private set; }
    public bool Favorite { get; private set; }
    public DateTime UpdatedAt { get; private set; }


    public void Update(string title, string? content)
    {
        Title = title.Trim();
        Content = content?.Trim();
        UpdatedAt = DateTime.UtcNow;
    }

    public void ToggleFavorite()
    {
        Favorite = !Favorite;
        UpdatedAt = DateTime.UtcNow;
    }
}

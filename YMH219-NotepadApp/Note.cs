namespace YMH219_NotepadApp;

public class Note
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Title { get; set; } = "";
    public string Content { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime ModifiedAt { get; set; } = DateTime.Now;

    public override string ToString() =>
        string.IsNullOrWhiteSpace(Title) ? "(Başlıksız)" : Title;
}

using System.Text;
using System.Text.Json;

namespace YMH219_NotepadApp;

public class NoteStorage
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public string FilePath { get; }

    public NoteStorage()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "YMH219-NotepadApp");
        FilePath = Path.Combine(folder, "notes.json");
    }

    // Dosya yoksa boş liste döner. Bozuksa JsonException fırlatır.
    public List<Note> Load()
    {
        if (!File.Exists(FilePath)) return new List<Note>();
        string json = File.ReadAllText(FilePath, Encoding.UTF8);
        return JsonSerializer.Deserialize<List<Note>>(json) ?? new List<Note>();
    }

    public void Save(List<Note> notes)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        string json = JsonSerializer.Serialize(notes, Options);
        File.WriteAllText(FilePath, json, Encoding.UTF8);
    }

    // Bozuk dosyayı yedekleyip yeni başlamak için
    public void BackupCorruptFile()
    {
        if (!File.Exists(FilePath)) return;
        string backup = FilePath + ".bak";
        File.Copy(FilePath, backup, true);
    }

    public static void ExportToTxt(Note note, string path)
    {
        using var writer = new StreamWriter(path, false, Encoding.UTF8);
        writer.WriteLine(note.Title);
        writer.WriteLine($"Oluşturma: {note.CreatedAt:dd.MM.yyyy HH:mm}");
        writer.WriteLine($"Son düzenleme: {note.ModifiedAt:dd.MM.yyyy HH:mm}");
        writer.WriteLine(new string('-', 30));
        writer.WriteLine(note.Content);
    }
}
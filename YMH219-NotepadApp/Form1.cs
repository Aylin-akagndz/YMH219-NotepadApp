namespace YMH219_NotepadApp;

public partial class Form1 : Form
{
    private readonly NoteStorage storage = new();
    private List<Note> notes = new();
    private Note? current;
    private bool loadingUi;

    private readonly TextBox txtSearch = new();
    private readonly ListBox lstNotes = new();
    private readonly TextBox txtTitle = new();
    private readonly TextBox txtContent = new();
    private readonly Label lblDates = new();
    private readonly Label lblStatus = new();

    public Form1()
    {
        InitializeComponent();

        Text = "Not Defteri - YMH219";
        ClientSize = new Size(800, 520);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;

        BuildUi();
        LoadNotes();
        RefreshList();
        ShowNote(null);
    }

    private void BuildUi()
    {
        txtSearch.SetBounds(10, 10, 250, 25);
        txtSearch.PlaceholderText = "Ara (başlık veya içerik)...";
        txtSearch.TextChanged += (s, e) => RefreshList();

        lstNotes.SetBounds(10, 40, 250, 430);
        lstNotes.SelectedIndexChanged += LstNotes_SelectedIndexChanged;

        var lblTitle = new Label { Text = "Başlık", Location = new Point(280, 12), AutoSize = true };
        txtTitle.SetBounds(280, 35, 510, 25);

        var lblContent = new Label { Text = "İçerik", Location = new Point(280, 70), AutoSize = true };
        txtContent.SetBounds(280, 92, 510, 300);
        txtContent.Multiline = true;
        txtContent.ScrollBars = ScrollBars.Vertical;
        txtContent.AcceptsReturn = true;

        lblDates.SetBounds(280, 400, 510, 20);

        var btnNew = MakeButton("Yeni", 280, BtnNew_Click);
        var btnSave = MakeButton("Kaydet", 370, BtnSave_Click);
        var btnDelete = MakeButton("Sil", 460, BtnDelete_Click);
        var btnExport = MakeButton("Dışa Aktar (.txt)", 550, BtnExport_Click);
        btnExport.Width = 130;

        lblStatus.SetBounds(10, 485, 780, 24);

        Controls.AddRange(new Control[]
        {
            txtSearch, lstNotes, lblTitle, txtTitle, lblContent, txtContent,
            lblDates, btnNew, btnSave, btnDelete, btnExport, lblStatus
        });
    }

    private static Button MakeButton(string text, int left, EventHandler onClick)
    {
        var b = new Button { Text = text };
        b.SetBounds(left, 430, 80, 32);
        b.Click += onClick;
        return b;
    }

    // ---------- Yükleme / kaydetme (JSON) ----------

    private void LoadNotes()
    {
        try
        {
            notes = storage.Load();
        }
        catch (System.Text.Json.JsonException)
        {
            try { storage.BackupCorruptFile(); } catch { }
            notes = new List<Note>();
            MessageBox.Show(
                "Not dosyası bozuk olduğu için okunamadı. Dosyanın yedeği alındı, boş bir listeyle başlanıyor.",
                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
        {
            notes = new List<Note>();
            MessageBox.Show("Not dosyası okunamadı: " + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void PersistNotes()
    {
        try
        {
            storage.Save(notes);
            lblStatus.Text = $"{notes.Count} not - kaydedildi ({DateTime.Now:HH:mm:ss})";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Notlar dosyaya kaydedilemedi: " + ex.Message,
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ---------- Arayüz yardımcıları ----------

    private void RefreshList()
    {
        string q = txtSearch.Text.Trim();
        var filtered = notes
            .Where(n => q.Length == 0
                || n.Title.Contains(q, StringComparison.CurrentCultureIgnoreCase)
                || n.Content.Contains(q, StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(n => n.ModifiedAt)
            .ToList();

        loadingUi = true;
        lstNotes.Items.Clear();
        foreach (var n in filtered) lstNotes.Items.Add(n);
        if (current != null && filtered.Contains(current))
            lstNotes.SelectedItem = current;
        loadingUi = false;

        lblStatus.Text = $"{notes.Count} not";
    }

    private void ShowNote(Note? n)
    {
        loadingUi = true;
        txtTitle.Text = n?.Title ?? "";
        txtContent.Text = n?.Content ?? "";
        lblDates.Text = n == null
            ? "Yeni not"
            : $"Oluşturma: {n.CreatedAt:dd.MM.yyyy HH:mm}    Son düzenleme: {n.ModifiedAt:dd.MM.yyyy HH:mm}";
        loadingUi = false;
    }

    private void LstNotes_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (loadingUi) return;
        if (lstNotes.SelectedItem is Note n)
        {
            current = n;
            ShowNote(n);
        }
    }

    // ---------- Düğmeler ----------

    private void BtnNew_Click(object? sender, EventArgs e)
    {
        current = null;
        loadingUi = true;
        lstNotes.ClearSelected();
        loadingUi = false;
        ShowNote(null);
        txtTitle.Focus();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        string title = txtTitle.Text.Trim();
        string content = txtContent.Text;

        if (title.Length == 0 && content.Trim().Length == 0)
        {
            MessageBox.Show("Başlık veya içerik boş olamaz.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (current == null)
        {
            current = new Note { Title = title, Content = content };
            notes.Add(current);
        }
        else
        {
            current.Title = title;
            current.Content = content;
            current.ModifiedAt = DateTime.Now;
        }

        PersistNotes();
        RefreshList();
        ShowNote(current);
    }

    private void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (current == null)
        {
            MessageBox.Show("Silmek için önce listeden bir not seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var result = MessageBox.Show($"'{current}' notu silinsin mi?", "Onay",
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (result != DialogResult.Yes) return;

        notes.Remove(current);
        current = null;
        PersistNotes();
        RefreshList();
        ShowNote(null);
    }

    private void BtnExport_Click(object? sender, EventArgs e)
    {
        if (current == null)
        {
            MessageBox.Show("Dışa aktarmak için önce listeden bir not seçin.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Metin dosyası (*.txt)|*.txt",
            FileName = string.Concat(current.ToString().Split(Path.GetInvalidFileNameChars()))
        };
        if (dialog.ShowDialog() != DialogResult.OK) return;

        try
        {
            NoteStorage.ExportToTxt(current, dialog.FileName);
            MessageBox.Show("Not .txt olarak kaydedildi.", "Bilgi",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Dosya yazılamadı: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

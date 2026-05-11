namespace Mobile_MyNotion.Models;

public class NoteListItem
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public DateTime UpdatedAt { get; set; }
    public bool IsTaskList { get; set; }
    public string TypeIcon => IsTaskList ? "✅" : "📝";

    public static NoteListItem FromNote(Note note) => new()
    {
        Id = note.Id,
        Title = note.Title,
        Subtitle = note.Content,
        UpdatedAt = note.UpdatedAt,
        IsTaskList = false
    };

    public static NoteListItem FromTaskList(TaskList list) => new()
    {
        Id = list.Id,
        Title = list.Title,
        Subtitle = list.Items.Count == 0
            ? "Sem itens"
            : $"{list.Items.Count(i => i.IsCompleted)}/{list.Items.Count} concluídos",
        UpdatedAt = list.UpdatedAt,
        IsTaskList = true
    };
}

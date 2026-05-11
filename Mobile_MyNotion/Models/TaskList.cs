namespace Mobile_MyNotion.Models;

public class TaskList
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Title { get; set; } = string.Empty;
    public List<TodoItem> Items { get; set; } = [];
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}

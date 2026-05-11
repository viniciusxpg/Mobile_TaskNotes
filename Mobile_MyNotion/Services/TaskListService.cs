using System.Text.Json;
using Mobile_MyNotion.Models;

namespace Mobile_MyNotion.Services;

public class TaskListService
{
    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "tasklists.json");
    private List<TaskList> _cache = [];

    public async Task<List<TaskList>> GetAllAsync()
    {
        if (_cache.Count > 0) return _cache;
        if (!File.Exists(_filePath)) return _cache;
        var json = await File.ReadAllTextAsync(_filePath);
        _cache = JsonSerializer.Deserialize<List<TaskList>>(json) ?? [];
        return _cache;
    }

    public async Task<TaskList?> GetAsync(string id)
    {
        var all = await GetAllAsync();
        return all.FirstOrDefault(t => t.Id == id);
    }

    public async Task SaveAsync(TaskList taskList)
    {
        var all = await GetAllAsync();
        var idx = all.FindIndex(t => t.Id == taskList.Id);
        taskList.UpdatedAt = DateTime.Now;
        if (idx >= 0) all[idx] = taskList;
        else all.Add(taskList);
        _cache = all;
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(all));
    }

    public async Task DeleteAsync(string id)
    {
        var all = await GetAllAsync();
        all.RemoveAll(t => t.Id == id);
        _cache = all;
        await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(all));
    }
}

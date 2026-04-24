using System.Text.Json;
using Mobile_MyNotion.Models;

namespace Mobile_MyNotion.Services;

public class NoteService
{
    private readonly string _filePath = Path.Combine(FileSystem.AppDataDirectory, "notes.json");
    private List<Note> _cache = [];

    public async Task<List<Note>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
            return _cache = [];

        var json = await File.ReadAllTextAsync(_filePath);
        _cache = JsonSerializer.Deserialize<List<Note>>(json) ?? [];
        return [.. _cache.OrderByDescending(n => n.UpdatedAt)];
    }

    public async Task SaveAsync(Note note)
    {
        await EnsureCacheAsync();
        var idx = _cache.FindIndex(n => n.Id == note.Id);
        note.UpdatedAt = DateTime.Now;
        if (idx >= 0)
            _cache[idx] = note;
        else
            _cache.Add(note);
        await FlushAsync();
    }

    public async Task DeleteAsync(string id)
    {
        await EnsureCacheAsync();
        _cache.RemoveAll(n => n.Id == id);
        await FlushAsync();
    }

    private async Task EnsureCacheAsync()
    {
        if (_cache.Count == 0 && File.Exists(_filePath))
            await GetAllAsync();
    }

    private Task FlushAsync() =>
        File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(_cache));
}

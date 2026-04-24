using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile_MyNotion.Models;
using Mobile_MyNotion.Services;

namespace Mobile_MyNotion.ViewModels;

public partial class NoteDetailViewModel(NoteService noteService) : ObservableObject, IQueryAttributable
{
    private Note _note = new();
    private string _originalTitle = string.Empty;
    private string _originalContent = string.Empty;

    public bool IsDeleted { get; private set; }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _content = string.Empty;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var id) && id is string noteId && !string.IsNullOrEmpty(noteId))
            _ = LoadNoteAsync(noteId);
    }

    private async Task LoadNoteAsync(string id)
    {
        var all = await noteService.GetAllAsync();
        _note = all.FirstOrDefault(n => n.Id == id) ?? new Note();
        Title = _note.Title;
        Content = _note.Content;
        _originalTitle = _note.Title;
        _originalContent = _note.Content;
    }

    public async Task SaveAsync()
    {
        if (IsDeleted) return;

        var trimmedTitle = Title.Trim();
        var trimmedContent = Content.Trim();

        if (string.IsNullOrEmpty(trimmedTitle) && string.IsNullOrEmpty(trimmedContent))
            return;

        if (trimmedTitle == _originalTitle && Content == _originalContent)
            return;

        if (string.IsNullOrEmpty(trimmedTitle))
        {
            var firstLine = trimmedContent.Split('\n')[0];
            trimmedTitle = firstLine.Length > 60 ? firstLine[..60] : firstLine;
        }

        _note.Title = trimmedTitle;
        _note.Content = Content;
        await noteService.SaveAsync(_note);
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Apagar nota",
            "Tem certeza que deseja apagar esta nota?",
            "Apagar",
            "Cancelar");

        if (!confirmed) return;

        IsDeleted = true;
        await noteService.DeleteAsync(_note.Id);
        await Shell.Current.GoToAsync("..");
    }
}

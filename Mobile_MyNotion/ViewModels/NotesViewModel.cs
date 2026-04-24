using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile_MyNotion.Models;
using Mobile_MyNotion.Services;
using Mobile_MyNotion.Views;

namespace Mobile_MyNotion.ViewModels;

public partial class NotesViewModel(NoteService noteService) : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<Note> _notes = [];

    [RelayCommand]
    private async Task LoadNotesAsync()
    {
        var list = await noteService.GetAllAsync();
        Notes = new ObservableCollection<Note>(list);
    }

    [RelayCommand]
    private Task NewNoteAsync() =>
        Shell.Current.GoToAsync(nameof(NoteDetailPage));

    [RelayCommand]
    private Task OpenNoteAsync(Note note) =>
        Shell.Current.GoToAsync($"{nameof(NoteDetailPage)}?id={note.Id}");

    [RelayCommand]
    private async Task DeleteNoteAsync(Note note)
    {
        await noteService.DeleteAsync(note.Id);
        Notes.Remove(note);
    }
}

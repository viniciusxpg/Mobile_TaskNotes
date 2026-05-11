using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile_MyNotion.Models;
using Mobile_MyNotion.Services;
using Mobile_MyNotion.Views;

namespace Mobile_MyNotion.ViewModels;

public partial class NotesViewModel(NoteService noteService, TaskListService taskListService) : ObservableObject
{
    [ObservableProperty]
    private ObservableCollection<NoteListItem> _items = [];

    [RelayCommand]
    private async Task LoadNotesAsync()
    {
        var notes = await noteService.GetAllAsync();
        var taskLists = await taskListService.GetAllAsync();

        var all = notes.Select(NoteListItem.FromNote)
            .Concat(taskLists.Select(NoteListItem.FromTaskList))
            .OrderByDescending(i => i.UpdatedAt);

        Items = new ObservableCollection<NoteListItem>(all);
    }

    [RelayCommand]
    private Task NewNoteAsync() =>
        Shell.Current.GoToAsync(nameof(NoteDetailPage));

    [RelayCommand]
    private Task NewTaskListAsync() =>
        Shell.Current.GoToAsync(nameof(TaskListDetailPage));

    [RelayCommand]
    private Task OpenItemAsync(NoteListItem item) =>
        item.IsTaskList
            ? Shell.Current.GoToAsync($"{nameof(TaskListDetailPage)}?id={item.Id}")
            : Shell.Current.GoToAsync($"{nameof(NoteDetailPage)}?id={item.Id}");

    [RelayCommand]
    private async Task DeleteItemAsync(NoteListItem item)
    {
        if (item.IsTaskList)
            await taskListService.DeleteAsync(item.Id);
        else
            await noteService.DeleteAsync(item.Id);
        Items.Remove(item);
    }
}

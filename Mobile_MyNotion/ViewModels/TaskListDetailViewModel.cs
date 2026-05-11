using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Mobile_MyNotion.Models;
using Mobile_MyNotion.Services;

namespace Mobile_MyNotion.ViewModels;

public partial class TaskListDetailViewModel(TaskListService taskListService) : ObservableObject, IQueryAttributable
{
    private TaskList _taskList = new();

    public bool IsDeleted { get; private set; }

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private ObservableCollection<TodoItem> _items = [];

    [ObservableProperty]
    private string _newItemText = string.Empty;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var id) && id is string listId && !string.IsNullOrEmpty(listId))
            _ = LoadAsync(listId);
    }

    private async Task LoadAsync(string id)
    {
        var list = await taskListService.GetAsync(id);
        if (list is null) return;
        _taskList = list;
        Title = list.Title;
        Items = new ObservableCollection<TodoItem>(list.Items);
    }

    [RelayCommand]
    private void AddItem()
    {
        if (string.IsNullOrWhiteSpace(NewItemText)) return;
        Items.Add(new TodoItem { Text = NewItemText.Trim() });
        NewItemText = string.Empty;
    }

    [RelayCommand]
    private void DeleteItem(TodoItem item) => Items.Remove(item);

    public async Task SaveAsync()
    {
        if (IsDeleted) return;

        var trimmedTitle = Title.Trim();
        if (string.IsNullOrEmpty(trimmedTitle) && Items.Count == 0) return;

        _taskList.Title = string.IsNullOrEmpty(trimmedTitle) ? "Lista sem título" : trimmedTitle;
        _taskList.Items = [.. Items];
        await taskListService.SaveAsync(_taskList);
    }

    [RelayCommand]
    private async Task DeleteListAsync()
    {
        bool confirmed = await Shell.Current.DisplayAlert(
            "Apagar lista",
            "Tem certeza que deseja apagar esta lista de tarefas?",
            "Apagar",
            "Cancelar");

        if (!confirmed) return;

        IsDeleted = true;
        await taskListService.DeleteAsync(_taskList.Id);
        await Shell.Current.GoToAsync("..");
    }
}

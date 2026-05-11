using CommunityToolkit.Mvvm.ComponentModel;

namespace Mobile_MyNotion.Models;

public partial class TodoItem : ObservableObject
{
    public string Id { get; set; } = Guid.NewGuid().ToString();

    [ObservableProperty]
    private string _text = string.Empty;

    [ObservableProperty]
    private bool _isCompleted;
}

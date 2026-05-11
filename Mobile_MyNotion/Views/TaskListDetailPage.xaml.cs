using Mobile_MyNotion.ViewModels;

namespace Mobile_MyNotion.Views;

public partial class TaskListDetailPage : ContentPage
{
    public TaskListDetailPage(TaskListDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is TaskListDetailViewModel vm)
            await vm.SaveAsync();
    }
}

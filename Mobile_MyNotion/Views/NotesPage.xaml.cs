using Mobile_MyNotion.ViewModels;

namespace Mobile_MyNotion.Views;

public partial class NotesPage : ContentPage
{
    public NotesPage(NotesViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is NotesViewModel vm)
            await vm.LoadNotesCommand.ExecuteAsync(null);
    }
}

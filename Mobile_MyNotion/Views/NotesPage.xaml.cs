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
        PickerOverlay.IsVisible = false;
        if (BindingContext is NotesViewModel vm)
            await vm.LoadNotesCommand.ExecuteAsync(null);
    }

    private void OnAddButtonClicked(object? sender, EventArgs e) =>
        PickerOverlay.IsVisible = true;

    private void OnOverlayTapped(object? sender, TappedEventArgs e) =>
        PickerOverlay.IsVisible = false;

    private async void OnNoteOptionTapped(object? sender, TappedEventArgs e)
    {
        PickerOverlay.IsVisible = false;
        if (BindingContext is NotesViewModel vm)
            await vm.NewNoteCommand.ExecuteAsync(null);
    }

    private async void OnTaskListOptionTapped(object? sender, TappedEventArgs e)
    {
        PickerOverlay.IsVisible = false;
        if (BindingContext is NotesViewModel vm)
            await vm.NewTaskListCommand.ExecuteAsync(null);
    }
}

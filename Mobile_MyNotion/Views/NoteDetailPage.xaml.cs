using Mobile_MyNotion.Graphics;
using Mobile_MyNotion.ViewModels;

namespace Mobile_MyNotion.Views;

public partial class NoteDetailPage : ContentPage
{
    private readonly LinedPaperDrawable _linesDrawable = new();

    public NoteDetailPage(NoteDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        LinesView.Drawable = _linesDrawable;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdateLineColor();
    }

    protected override async void OnDisappearing()
    {
        base.OnDisappearing();
        if (BindingContext is NoteDetailViewModel vm)
            await vm.SaveAsync();
    }

    private void UpdateLineColor()
    {
        var isDark = Application.Current?.RequestedTheme == AppTheme.Dark;
        _linesDrawable.LineColor = isDark
            ? Color.FromArgb("#303030")
            : Color.FromArgb("#E8E8E8");
        LinesView.Invalidate();
    }
}

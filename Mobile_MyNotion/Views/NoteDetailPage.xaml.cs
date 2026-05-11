using Mobile_MyNotion.Graphics;
using Mobile_MyNotion.ViewModels;

namespace Mobile_MyNotion.Views;

public partial class NoteDetailPage : ContentPage
{
    private readonly LinedPaperDrawable _linesDrawable = new();
    private bool _linesMeasured = false;

    public NoteDetailPage(NoteDetailViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        LinesView.Drawable = _linesDrawable;
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        // Read the real line height from the probe Label once layout is ready
        if (!_linesMeasured && LineProbe.Height > 0)
        {
            _linesMeasured = true;
            var lineH = (float)LineProbe.Height;
            _linesDrawable.LineH = lineH;
            // TopOffset: Editor's internal top padding (~3dp) + one line height
            _linesDrawable.TopOffset = lineH + 3f;
            LinesView.Invalidate();
        }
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

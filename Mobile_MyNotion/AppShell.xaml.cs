using Mobile_MyNotion.Views;

namespace Mobile_MyNotion;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(NoteDetailPage), typeof(NoteDetailPage));
        Routing.RegisterRoute(nameof(TaskListDetailPage), typeof(TaskListDetailPage));
    }
}

namespace Lista;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SzczegolyPage), typeof(SzczegolyPage));
        Routing.RegisterRoute(nameof(FormularzPage), typeof(FormularzPage));
    }
}
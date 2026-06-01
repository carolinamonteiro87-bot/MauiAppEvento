namespace MauiAppEvento;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SobrePage), typeof(SobrePage));
        Routing.RegisterRoute(nameof(ReservaPage), typeof(ReservaPage));
        Routing.RegisterRoute(nameof(ResumoPage), typeof(ResumoPage));
    }
}
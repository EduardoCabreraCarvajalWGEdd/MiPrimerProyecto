
namespace GestionUsuariosSQLite;

public partial class App : Application
{
    private readonly IServiceProvider _services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        _services = services;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        // La página se crea después de cargar los estilos
        var mainPage = _services.GetRequiredService<MainPage>();

        return new Window(new NavigationPage(mainPage));
    }
}

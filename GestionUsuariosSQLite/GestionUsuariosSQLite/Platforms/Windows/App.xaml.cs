using Microsoft.UI.Xaml;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace GestionUsuariosSQLite.WinUI
{
    /// <summary>
    /// Provides application-specific behavior to supplement the default Application class.
    /// </summary>
    public partial class App : MauiWinUIApplication
    {
        /// <summary>
        /// Initializes the singleton application object.  This is the first line of authored code
        /// executed, and as such is the logical equivalent of main() or WinMain().
        /// </summary>
        public App()
        {
            // Diagnóstico temporal: guarda los errores en error.txt (escritorio)
            var log = System.IO.Path.Combine(
                System.Environment.GetFolderPath(
                    System.Environment.SpecialFolder.DesktopDirectory),
                "error.txt");

            System.AppDomain.CurrentDomain.FirstChanceException += (s, e) =>
            {
                try { System.IO.File.AppendAllText(log, e.Exception + "\n\n"); }
                catch { }
            };

            this.UnhandledException += (s, e) =>
            {
                try { System.IO.File.AppendAllText(log, "NO CONTROLADA: " + e.Message + "\n" + e.Exception + "\n\n"); }
                catch { }
            };

            this.InitializeComponent();
        }

        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }

}

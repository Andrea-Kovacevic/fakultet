using System.Windows;
using Core.Controller;
using Core.Storage;

namespace WpfClient;

public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        // Model/podaci: ucitavanje stanja sistema pri pokretanju
        var ctx = new DataContext();
        ctx.Load();

        // Kontroleri (C iz MVC) - jedini nacin na koji GUI pristupa Core sloju
        var window = new MainWindow(
            new PosetilacController(ctx),
            new AutorController(ctx),
            new KnjigaController(ctx),
            new IzdavacController(ctx),
            new AppController(ctx));
        window.Show();
    }
}

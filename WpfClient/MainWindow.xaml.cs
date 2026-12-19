using System.Windows;
using Core.Controller;

namespace WpfClient;

public partial class MainWindow : Window
{
    private readonly PosetilacController _posetilacController;
    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;
    private readonly IzdavacController _izdavacController;
    private readonly AppController _appController;

    public MainWindow(
        PosetilacController posetilacController,
        AutorController autorController,
        KnjigaController knjigaController,
        IzdavacController izdavacController,
        AppController appController)
    {
        InitializeComponent();

        _posetilacController = posetilacController;
        _autorController = autorController;
        _knjigaController = knjigaController;
        _izdavacController = izdavacController;
        _appController = appController;

        DataContext = this;
        RefreshAutori();
        RefreshKnjige();

        InitStatusBar();
    }

    private static void Warn(Window owner, string message) =>
    MessageBox.Show(owner, message, "Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Error(Window owner, string message) =>
        MessageBox.Show(owner, message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

    private static bool Confirm(Window owner, string message, string title) =>
        MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
}
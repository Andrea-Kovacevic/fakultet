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
    }
}
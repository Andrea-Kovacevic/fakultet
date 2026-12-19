using Core.Controller;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Core.Observer;

namespace WpfClient;

public partial class MainWindow : Window
{
    private readonly PosetilacController _posetilacController;
    private readonly AutorController _autorController;
    private readonly KnjigaController _knjigaController;
    private readonly IzdavacController _izdavacController;
    private readonly AppController _appController;

    private const int PosetiociTab = 0, AutoriTab = 1, KnjigeTab = 2;

    public MainWindow(
        PosetilacController posetilacController,
        AutorController autorController,
        KnjigaController knjigaController,
        IzdavacController izdavacController,
        AppController appController)
    {
        InitializeComponent();
        DataContext = this;

        _posetilacController = posetilacController;
        _autorController = autorController;
        _knjigaController = knjigaController;
        _izdavacController = izdavacController;
        _appController = appController;

        Width = SystemParameters.PrimaryScreenWidth * 0.75;
        Height = SystemParameters.PrimaryScreenHeight * 0.75;

        _posetilacController.Subscribe(new ActionObserver(RefreshPosetioci));
        _autorController.Subscribe(new ActionObserver(RefreshAutori));
        _knjigaController.Subscribe(new ActionObserver(RefreshKnjige));

        RefreshPosetioci();
        RefreshAutori();
        RefreshKnjige();

        InitStatusBar();
    }

    private void New_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        switch (MainTabs.SelectedIndex)
        {
            case PosetiociTab: AddPosetilac(); break;
            case AutoriTab: AddAutor(); break;
            case KnjigeTab: AddKnjiga(); break;
        }
    }

    private void Edit_Executed(object sender, ExecutedRoutedEventArgs e) => EditSelected();

    private void Delete_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        switch (MainTabs.SelectedIndex)
        {
            case PosetiociTab: DeletePosetilac(); break;
            case AutoriTab: DeleteAutor(); break;
            case KnjigeTab: DeleteKnjiga(); break;
        }
    }

    private void EditSelected()
    {
        switch (MainTabs.SelectedIndex)
        {
            case PosetiociTab: EditPosetilac(); break;
            case AutoriTab: EditAutor(); break;
            case KnjigeTab: EditKnjiga(); break;
        }
    }

    private void Grid_MouseDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is DataGrid grid && e.OriginalSource is DependencyObject source &&
         ItemsControl.ContainerFromElement(grid, source) is DataGridRow)
            EditSelected();
    }

    private static void Warn(Window owner, string message) =>
    MessageBox.Show(owner, message, "Sajam knjiga", MessageBoxButton.OK, MessageBoxImage.Warning);

    private static void Error(Window owner, string message) =>
        MessageBox.Show(owner, message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);

    private static bool Confirm(Window owner, string message, string title) =>
        MessageBox.Show(owner, message, title, MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes;
}
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;


namespace WpfClient;

public partial class MainWindow
{
    private readonly DispatcherTimer _clock = new() { Interval = TimeSpan.FromSeconds(1) };


    private void InitStatusBar()
    {
        MainTabs.SelectionChanged += MainTabs_SelectionChanged;
        Loaded += (_, _) => UpdateStatusText(); 
        _clock.Tick += (_, _) => UpdateClock();
        _clock.Start();
        UpdateClock();
        UpdateStatusText();
    }

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (!ReferenceEquals(e.OriginalSource, MainTabs)) return;
        UpdateStatusText();
    }

    private void UpdateStatusText()
    {
        StatusText.Text = $"Sajam knjiga";
    }

    private void UpdateClock()
    {
        DateTimeText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");
    }


    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        _appController.Save();
        MessageBox.Show(this, "Stanje aplikacije je sačuvano.", "Sajam knjiga",
                        MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Close_Executed(object sender, ExecutedRoutedEventArgs e) => Close();

    private void OpenPosetioci_Click(object sender, RoutedEventArgs e) { }
    private void OpenAutori_Click(object sender, RoutedEventArgs e) { }
    private void OpenKnjige_Click(object sender, RoutedEventArgs e) { }

    private void OpenIzdavaci_Click(object sender, RoutedEventArgs e) { }

    private void About_Executed(object sender, ExecutedRoutedEventArgs e) { }

    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _clock.Stop();
        _appController.Save();
    }
}

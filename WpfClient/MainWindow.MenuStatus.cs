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
    }

    private void MainTabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
    }

    private void UpdateStatusText()
    {
    }

    private void UpdateClock()
    {

    }


    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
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

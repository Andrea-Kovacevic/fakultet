using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using WpfClient.Views;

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
        string tab = MainTabs.SelectedItem is TabItem item
            ? item.Header?.ToString() ?? ""
            : MainTabs.SelectedIndex switch { AutoriTab => "Autori", KnjigeTab => "Knjige", _ => "Posetioci" };
        StatusText.Text = $"Sajam knjiga - {tab}";
    }

    private void UpdateClock() =>
        DateTimeText.Text = DateTime.Now.ToString("HH:mm dd.MM.yyyy.");



    private void Save_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        _appController.Save();
        MessageBox.Show(this, "Stanje aplikacije je sačuvano.", "Sajam knjiga",
                        MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Close_Executed(object sender, ExecutedRoutedEventArgs e) => Close();

    private void OpenPosetioci_Executed(object sender, ExecutedRoutedEventArgs e) => MainTabs.SelectedIndex = PosetiociTab;
    private void OpenKnjige_Executed(object sender, ExecutedRoutedEventArgs e) => MainTabs.SelectedIndex = KnjigeTab;
    private void OpenAutori_Executed(object sender, ExecutedRoutedEventArgs e) => MainTabs.SelectedIndex = AutoriTab;
    private void OpenIzdavaci_Executed(object sender, ExecutedRoutedEventArgs e) =>
        new IzdavaciWindow(_izdavacController) { Owner = this }.Show();

    private void About_Executed(object sender, ExecutedRoutedEventArgs e) => new AboutWindow { Owner = this }.ShowDialog();
    private void Window_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _clock.Stop();
        _appController.Save();
    }

    private void Search_Executed(object sender, ExecutedRoutedEventArgs e)
    {
        SearchBox.Focus();
    }
}

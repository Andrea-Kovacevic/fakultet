using System.Collections.ObjectModel;
using System.Windows;
using Core.Controller;
using WpfClient.DTO;

namespace WpfClient.Views;

public partial class IzdavaciWindow : Window
{
    private readonly IzdavacController _controller;
    public ObservableCollection<IzdavacDTO> Izdavaci { get; } = new();

    public IzdavaciWindow(IzdavacController controller)
    {
        InitializeComponent();
        DataContext = this;
        _controller = controller;
        Refresh();
    }

    private void Refresh()
    {
        Izdavaci.Clear();
        foreach (var i in _controller.GetAll())
            Izdavaci.Add(new IzdavacDTO(i));
    }
}
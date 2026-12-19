using System.Windows;
using System.Windows.Controls;
using Core.Controller;
using WpfClient.DTO;

namespace WpfClient.Views;


public partial class KnjigaWindow : Window
{
    private readonly KnjigaController _controller;
    private readonly bool _isEdit;
    public KnjigaDTO Dto { get; }

    public KnjigaWindow(KnjigaController knjigaController, AutorController autorController,
                        IzdavacController izdavacController, KnjigaDTO? existing = null)
    {
        InitializeComponent();
        _controller = knjigaController;
        _isEdit = existing != null;
        Dto = existing ?? new KnjigaDTO();


        var izdavaci = new List<IzdavacDTO> { IzdavacDTO.None };
        izdavaci.AddRange(izdavacController.GetAll().Select(i => new IzdavacDTO(i)));
        PublisherCombo.ItemsSource = izdavaci;


        var autori = autorController.GetAll().Select(a => new AutorDTO(a)).ToList();
        AuthorsList.ItemsSource = autori;

        var dodeljeni = Dto.AutoriIds.ToList();
        foreach (var a in autori)
            if (dodeljeni.Contains(a.BrojLicneKarte))
                AuthorsList.SelectedItems.Add(a);

        if (_isEdit)
        {
            Title = "Izmena knjige";
            IsbnTextBox.IsReadOnly = true;   
        }
        else Title = "Dodavanje knjige";

        DataContext = Dto;
        Dto.PropertyChanged += (_, _) => UpdateConfirmButton();
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton() => ConfirmButton.IsEnabled = Dto.IsValid;

    private void AuthorsList_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        Dto.SetAutori(AuthorsList.SelectedItems.Cast<AutorDTO>().Select(a => a.BrojLicneKarte));

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        var model = Dto.ToKnjiga();
        bool ok = _isEdit
            ? _controller.Edit(Dto.Isbn.Trim(), model, out string error)
            : _controller.Add(model, out error);

        if (!ok)
        {
            MessageBox.Show(this, error, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        DialogResult = true;
    }
}

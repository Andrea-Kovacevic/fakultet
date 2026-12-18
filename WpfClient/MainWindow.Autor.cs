using System;
using System.Collections.Generic;
using System.Text;
using System.Collections.ObjectModel;
using System.Windows;
using WpfClient.DTO;
using WpfClient.Views;

namespace WpfClient;

public partial class MainWindow
{
    public ObservableCollection<AutorDTO> Autori { get; } = new();
    public AutorDTO? SelectedAutor { get; set; }

    private void RefreshAutori()
    {
        Autori.Clear();
        foreach (var a in _autorController.GetAll())
            Autori.Add(new AutorDTO(a));
    }

    private void AddAutor() =>
        new AutorWindow(_autorController) { Owner = this }.ShowDialog();

    private void EditAutor()
    {
        if (SelectedAutor == null) { Warn(this, "Izaberite autora u tabeli."); return; }
        var model = _autorController.GetById(SelectedAutor.BrojLicneKarte);
        if (model == null) return;
        new AutorWindow(_autorController, new AutorDTO(model)) { Owner = this }.ShowDialog();
    }

    private void DeleteAutor()
    {
        if (SelectedAutor == null) { Warn(this, "Izaberite autora u tabeli."); return; }
        if (!Confirm(this, "Da li ste sigurni da želite da obrišete autora?", "Brisanje autora")) return;

        // referencijalne zavisnosti resava kontroler (autor jedini autor knjige -> zabranjeno; sef izdavaca -> uklanja se)
        if (!_autorController.Delete(SelectedAutor.BrojLicneKarte, out string message))
            Error(this, message);
        else if (message.Length > 0)
            MessageBox.Show(this, message, "Brisanje autora", MessageBoxButton.OK, MessageBoxImage.Information);
    }
}

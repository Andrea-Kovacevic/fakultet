using System;
using System.Collections.Generic;
using System.Text;

using System.Collections.ObjectModel;
using WpfClient.DTO;


namespace WpfClient;

public partial class MainWindow
{
    public ObservableCollection<KnjigaDTO> Knjige { get; } = new();
    public KnjigaDTO? SelectedKnjiga { get; set; }

    private void RefreshKnjige()
    {
        Knjige.Clear();
        foreach (var k in _knjigaController.GetAll())
            Knjige.Add(new KnjigaDTO(k));
    }

    private void DeleteKnjiga()
    {
        if (SelectedKnjiga == null) { Warn(this, "Izaberite knjigu u tabeli."); return; }
        if (!Confirm(this, "Da li ste sigurni da želite da obrišete knjigu?\nBriše se i njena istorija kupovine i uklanja se sa lista želja.",
                     "Brisanje knjige")) return;
        if (!_knjigaController.Delete(SelectedKnjiga.Isbn))
            Error(this, "Brisanje knjige nije uspelo.");

        RefreshKnjige();
    }
}

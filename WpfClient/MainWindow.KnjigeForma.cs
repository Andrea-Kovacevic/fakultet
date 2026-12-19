using System.Windows;
using WpfClient.DTO;
using WpfClient.Views;

namespace WpfClient;

public partial class MainWindow
{
    private void AddKnjiga()
    {
        new KnjigaWindow(_knjigaController, _autorController, _izdavacController) { Owner = this }.ShowDialog();
        RefreshKnjige();
    }

    private void EditKnjiga()
    {
        if (SelectedKnjiga == null) { Warn(this, "Izaberite knjigu u tabeli."); return; }
        var model = _knjigaController.GetById(SelectedKnjiga.Isbn);
        if (model == null) return;
        new KnjigaWindow(_knjigaController, _autorController, _izdavacController, new KnjigaDTO(model)) { Owner = this }.ShowDialog();

        RefreshKnjige();
    }
}

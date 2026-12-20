using System.Collections.ObjectModel;
using System.Windows;
using WpfClient.DTO;
using WpfClient.Views;

namespace WpfClient;

public partial class MainWindow
{
    public ObservableCollection<PosetilacDTO> Posetioci { get; } = new();
    public PosetilacDTO? SelectedPosetilac { get; set; }
    private void RefreshPosetioci()
    {
        Posetioci.Clear();
        foreach (var p in _posetilacController.GetAll())
            Posetioci.Add(new PosetilacDTO(p));
    }

    private void AddPosetilac()
    {
        new PosetiociWindow(_posetilacController) { Owner = this }.ShowDialog();
        RefreshPosetioci();
    }

    private void EditPosetilac()
    {
        if (SelectedPosetilac == null) { Warn(this, "Izaberite posetioca u tabeli."); return; }
        var model = _posetilacController.GetById(SelectedPosetilac.BrojClanskeKarte);
        if (model == null) return;
        new PosetiociWindow(_posetilacController, new PosetilacDTO(model)) { Owner = this }.ShowDialog();
        RefreshPosetioci();
    }

    private void DeletePosetilac()
    {
        if (SelectedPosetilac == null) { Warn(this, "Izaberite posetioca u tabeli."); return; }
        if (!Confirm(this, "Da li ste sigurni da želite da obrišete posetioca?", "Brisanje posetioca")) return;
        if (!_posetilacController.Delete(SelectedPosetilac.BrojClanskeKarte))
            Error(this, "Brisanje posetioca nije uspelo.");
        RefreshPosetioci();
    }
}

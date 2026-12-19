using System.Text.RegularExpressions;
using Core.Models;

namespace WpfClient.DTO;

public class PosetilacDTO : DtoBase
{
    private string _broj = "", _ime = "", _prezime = "", _telefon = "", _email = "";
    private string _godina = DateTime.Today.Year.ToString();
    private string _ulica = "", _brojAdrese = "", _grad = "", _drzava = "Srbija";
    private DateTime? _datumRodjenja;
    private StatusClanstva _status = StatusClanstva.Redovan;

    public PosetilacDTO() { }

    public PosetilacDTO(Posetilac p)
    {
        _broj = p.BrojClanskeKarte;
        _ime = p.Ime;
        _prezime = p.Prezime;
        _datumRodjenja = p.DatumRodjenja;
        _telefon = p.Telefon;
        _email = p.Email;
        _godina = p.GodinaClanstva.ToString();
        _status = p.Status;
        _ulica = p.Adresa.Ulica;
        _brojAdrese = p.Adresa.Broj;
        _grad = p.Adresa.Grad;
        _drzava = p.Adresa.Drzava;

        ProsecnaOcena = p.ProsecnaOcena;
        Potroseno = p.Kupovine.Sum(k => k.Knjiga?.Cena ?? 0);
        Kupovine = p.Kupovine.Select(k => new KupovinaDTO(k)).ToList();
        ListaZelja = p.ListaZelja.Select(k => new KnjigaDTO(k)).ToList();
    }

    public string BrojClanskeKarte { get => _broj; set => SetField(ref _broj, value); }
    public string Ime { get => _ime; set => SetField(ref _ime, value); }
    public string Prezime { get => _prezime; set => SetField(ref _prezime, value); }
    public DateTime? DatumRodjenja { get => _datumRodjenja; set => SetField(ref _datumRodjenja, value); }
    public string Telefon { get => _telefon; set => SetField(ref _telefon, value); }
    public string Email { get => _email; set => SetField(ref _email, value); }
    public StatusClanstva Status { get => _status; set => SetField(ref _status, value); }

    // numericka polja se u formi drze kao tekst (da bi se neispravan unos mogao validirati)
    public string GodinaClanstvaText { get => _godina; set => SetField(ref _godina, value); }
    public int GodinaClanstva => int.TryParse(_godina?.Trim(), out int g) ? g : 0;

    public string Ulica { get => _ulica; set { if (SetField(ref _ulica, value)) OnPropertyChanged(nameof(AdresaPrikaz)); } }
    public string BrojAdrese { get => _brojAdrese; set { if (SetField(ref _brojAdrese, value)) OnPropertyChanged(nameof(AdresaPrikaz)); } }
    public string Grad { get => _grad; set { if (SetField(ref _grad, value)) OnPropertyChanged(nameof(AdresaPrikaz)); } }
    public string Drzava { get => _drzava; set { if (SetField(ref _drzava, value)) OnPropertyChanged(nameof(AdresaPrikaz)); } }

    public string AdresaPrikaz => ToAdresa().ToString();

    // samo za prikaz (tab "Kupljene" / "Zelje")
    public double ProsecnaOcena { get; }
    public decimal Potroseno { get; }
    public List<KupovinaDTO> Kupovine { get; } = new();
    public List<KnjigaDTO> ListaZelja { get; } = new();

    private Adresa ToAdresa() => new()
    {
        Ulica = _ulica.Trim(),
        Broj = _brojAdrese.Trim(),
        Grad = _grad.Trim(),
        Drzava = _drzava.Trim()
    };

    public Posetilac ToPosetilac() => new()
    {
        BrojClanskeKarte = _broj.Trim(),
        Ime = _ime.Trim(),
        Prezime = _prezime.Trim(),
        DatumRodjenja = _datumRodjenja ?? DateTime.Today,
        Telefon = _telefon.Trim(),
        Email = _email.Trim(),
        GodinaClanstva = GodinaClanstva,
        Status = _status,
        Adresa = ToAdresa()
    };

    protected override IEnumerable<string> ValidatedProperties => new[]
    {
        nameof(BrojClanskeKarte), nameof(Ime), nameof(Prezime), nameof(DatumRodjenja),
        nameof(Telefon), nameof(Email), nameof(GodinaClanstvaText),
        nameof(Ulica), nameof(BrojAdrese), nameof(Grad), nameof(Drzava)
    };

    protected override string? Validate(string propertyName) => propertyName switch
    {
        nameof(BrojClanskeKarte) => ValidateCard(),
        nameof(Ime) => Required(_ime, "Ime"),
        nameof(Prezime) => Required(_prezime, "Prezime"),
        nameof(DatumRodjenja) => _datumRodjenja == null ? "Datum rođenja je obavezno polje."
                                 : _datumRodjenja > DateTime.Today ? "Datum rođenja ne može biti u budućnosti." : null,
        nameof(Telefon) => Required(_telefon, "Telefon") ??
                           (Regex.IsMatch(_telefon.Trim(), @"^[0-9+\-/ ]{6,20}$") ? null : "Telefon nije validan."),
        nameof(Email) => Required(_email, "E-mail") ??
                         (Regex.IsMatch(_email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "E-mail nije validan."),
        nameof(GodinaClanstvaText) => ValidateInt(_godina, "Godina članstva", 1900, DateTime.Today.Year),
        nameof(Ulica) => Required(_ulica, "Ulica"),
        nameof(BrojAdrese) => Required(_brojAdrese, "Broj"),
        nameof(Grad) => Required(_grad, "Grad"),
        nameof(Drzava) => Required(_drzava, "Država"),
        _ => null
    };

    private string? ValidateCard()
    {
        string? req = Required(_broj, "Broj članske karte");
        if (req != null) return req;
        return Regex.IsMatch(_broj.Trim(), @"^[A-Za-z]{1,3}-\d+-\d{4}$")
            ? null : "Format broja članske karte: SK-1-2023.";
    }
}

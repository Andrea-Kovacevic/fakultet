using System.Globalization;
using System.Text.RegularExpressions;
using Core.Models;

namespace WpfClient.DTO;

public class KnjigaDTO : DtoBase
{
    private string _isbn = "", _naziv = "", _zanr = "";
    private string _godina = DateTime.Today.Year.ToString(), _cena = "", _strane = "";
    private string _izdavacSifra = "";
    private List<string> _autoriIds = new();

    public KnjigaDTO() { }

    public KnjigaDTO(Knjiga k)
    {
        _isbn = k.Isbn;
        _naziv = k.Naziv;
        _zanr = k.Zanr;
        _godina = k.GodinaIzdanja.ToString();
        _cena = k.Cena.ToString(CultureInfo.InvariantCulture);
        _strane = k.BrojStrana.ToString();
        _izdavacSifra = k.IzdavacSifra ?? "";
        _autoriIds = k.AutoriIds.ToList();

        AutoriText = string.Join(", ", k.Autori.Select(a => $"{a.Ime} {a.Prezime}"));
        IzdavacNaziv = k.Izdavac?.Naziv ?? "-";
    }

    public string Isbn { get => _isbn; set => SetField(ref _isbn, value); }
    public string Naziv { get => _naziv; set => SetField(ref _naziv, value); }
    public string Zanr { get => _zanr; set => SetField(ref _zanr, value); }

    public string GodinaIzdanjaText { get => _godina; set => SetField(ref _godina, value); }
    public string CenaText { get => _cena; set => SetField(ref _cena, value); }
    public string BrojStranaText { get => _strane; set => SetField(ref _strane, value); }

    public int GodinaIzdanja => int.TryParse(_godina?.Trim(), out int g) ? g : 0;
    public decimal Cena => TryParseCena(out decimal c) ? c : 0;
    public int BrojStrana => int.TryParse(_strane?.Trim(), out int s) ? s : 0;

    public string IzdavacSifra { get => _izdavacSifra; set => SetField(ref _izdavacSifra, value ?? ""); }

    public IReadOnlyList<string> AutoriIds => _autoriIds;

    public void SetAutori(IEnumerable<string> ids)
    {
        _autoriIds = ids.ToList();
        OnPropertyChanged(nameof(AutoriIds));
        OnPropertyChanged(nameof(IsValid));
    }

    public string AutoriText { get; } = "";
    public string IzdavacNaziv { get; } = "-";

    private bool TryParseCena(out decimal value) =>
        decimal.TryParse((_cena ?? "").Trim().Replace(',', '.'), NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture, out value) && value >= 0;

    public Knjiga ToKnjiga() => new()
    {
        Isbn = _isbn.Trim(),
        Naziv = _naziv.Trim(),
        Zanr = _zanr.Trim(),
        GodinaIzdanja = GodinaIzdanja,
        Cena = Cena,
        BrojStrana = BrojStrana,
        AutoriIds = _autoriIds.ToList(),
        IzdavacSifra = string.IsNullOrEmpty(_izdavacSifra) ? null : _izdavacSifra
    };

    protected override IEnumerable<string> ValidatedProperties => new[]
    {
        nameof(Isbn), nameof(Naziv), nameof(Zanr), nameof(GodinaIzdanjaText),
        nameof(CenaText), nameof(BrojStranaText), nameof(AutoriIds)
    };

    protected override string? Validate(string propertyName) => propertyName switch
    {
        nameof(Isbn) => Required(_isbn, "ISBN") ??
                        (Regex.IsMatch(_isbn.Trim(), @"^[0-9Xx\-]{3,17}$") ? null : "ISBN može sadržati cifre i crtice."),
        nameof(Naziv) => Required(_naziv, "Naziv"),
        nameof(Zanr) => Required(_zanr, "Žanr"),
        nameof(GodinaIzdanjaText) => ValidateInt(_godina, "Godina izdanja", 1400, DateTime.Today.Year),
        nameof(CenaText) => string.IsNullOrWhiteSpace(_cena) ? "Cena je obavezno polje."
                            : TryParseCena(out _) ? null : "Cena mora biti nenegativan broj.",
        nameof(BrojStranaText) => ValidateInt(_strane, "Broj strana", 1, 100000),
        nameof(AutoriIds) => _autoriIds.Count == 0 ? "Izaberite bar jednog autora." : null,
        _ => null
    };
}

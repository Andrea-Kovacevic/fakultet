using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace WpfClient.DTO;

public class AutorDTO : DtoBase
{
    private string _lk = "", _ime = "", _prezime = "", _telefon = "", _email = "";
    private string _iskustvo = "0";
    private string _ulica = "", _brojAdrese = "", _grad = "", _drzava = "Srbija";
    private DateTime? _datumRodjenja;

    public AutorDTO() { }

    public AutorDTO(Autor a)
    {
        _lk = a.BrojLicneKarte;
        _ime = a.Ime;
        _prezime = a.Prezime;
        _datumRodjenja = a.DatumRodjenja;
        _telefon = a.Telefon;
        _email = a.Email;
        _iskustvo = a.GodineIskustva.ToString();
        _ulica = a.Adresa.Ulica;
        _brojAdrese = a.Adresa.Broj;
        _grad = a.Adresa.Grad;
        _drzava = a.Adresa.Drzava;
    }

    public string BrojLicneKarte { get => _lk; set => SetField(ref _lk, value); }
    public string Ime { get => _ime; set => SetField(ref _ime, value); }
    public string Prezime { get => _prezime; set => SetField(ref _prezime, value); }
    public DateTime? DatumRodjenja { get => _datumRodjenja; set => SetField(ref _datumRodjenja, value); }
    public string Telefon { get => _telefon; set => SetField(ref _telefon, value); }
    public string Email { get => _email; set => SetField(ref _email, value); }
    public string GodineIskustvaText { get => _iskustvo; set => SetField(ref _iskustvo, value); }
    public int GodineIskustva => int.TryParse(_iskustvo?.Trim(), out int g) ? g : 0;

    public string Ulica { get => _ulica; set => SetField(ref _ulica, value); }
    public string BrojAdrese { get => _brojAdrese; set => SetField(ref _brojAdrese, value); }
    public string Grad { get => _grad; set => SetField(ref _grad, value); }
    public string Drzava { get => _drzava; set => SetField(ref _drzava, value); }

    
    public string DisplayName => $"{_ime} {_prezime} ({_lk})";

    public Autor ToAutor() => new()
    {
        BrojLicneKarte = _lk.Trim(),
        Ime = _ime.Trim(),
        Prezime = _prezime.Trim(),
        DatumRodjenja = _datumRodjenja ?? DateTime.Today,
        Telefon = _telefon.Trim(),
        Email = _email.Trim(),
        GodineIskustva = GodineIskustva,
        Adresa = new Adresa { Ulica = _ulica.Trim(), Broj = _brojAdrese.Trim(), Grad = _grad.Trim(), Drzava = _drzava.Trim() }
    };

    protected override IEnumerable<string> ValidatedProperties => new[]
    {
        nameof(BrojLicneKarte), nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(Telefon),
        nameof(Email), nameof(GodineIskustvaText), nameof(Ulica), nameof(BrojAdrese), nameof(Grad), nameof(Drzava)
    };

    protected override string? Validate(string propertyName) => propertyName switch
    {
        nameof(BrojLicneKarte) => Required(_lk, "Broj lične karte") ??
                                  (Regex.IsMatch(_lk.Trim(), @"^[A-Za-z0-9\-]{3,20}$") ? null : "Broj lične karte nije validan."),
        nameof(Ime) => Required(_ime, "Ime"),
        nameof(Prezime) => Required(_prezime, "Prezime"),
        nameof(DatumRodjenja) => _datumRodjenja == null ? "Datum rođenja je obavezno polje."
                                 : _datumRodjenja > DateTime.Today ? "Datum rođenja ne može biti u budućnosti." : null,
        nameof(Telefon) => Required(_telefon, "Telefon") ??
                           (Regex.IsMatch(_telefon.Trim(), @"^[0-9+\-/ ]{6,20}$") ? null : "Telefon nije validan."),
        nameof(Email) => Required(_email, "E-mail") ??
                         (Regex.IsMatch(_email.Trim(), @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? null : "E-mail nije validan."),
        nameof(GodineIskustvaText) => ValidateInt(_iskustvo, "Godine iskustva", 0, 80),
        nameof(Ulica) => Required(_ulica, "Ulica"),
        nameof(BrojAdrese) => Required(_brojAdrese, "Broj"),
        nameof(Grad) => Required(_grad, "Grad"),
        nameof(Drzava) => Required(_drzava, "Država"),
        _ => null
    };
}

using Core.Models;

namespace WpfClient.DTO;

public class IzdavacDTO
{
    public static IzdavacDTO None => new() { Sifra = "", Naziv = "— bez izdavača —" };

    public string Sifra { get; init; } = "";
    public string Naziv { get; init; } = "";
    public string SefNaziv { get; init; } = "-";
    public int BrojKnjiga { get; init; }

    public IzdavacDTO() { }

    public IzdavacDTO(Izdavac i)
    {
        Sifra = i.Sifra;
        Naziv = i.Naziv;
        SefNaziv = i.Sef != null ? $"{i.Sef.Ime} {i.Sef.Prezime}" : "-";
        BrojKnjiga = i.Knjige.Count;
    }
}

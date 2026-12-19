using Core.Models;

namespace WpfClient.DTO;

/// <summary>Red u tabeli kupljenih knjiga (tab "Kupljene" u izmeni posetioca).</summary>
public class KupovinaDTO
{
    public string Isbn { get; }
    public string Naziv { get; }
    public DateTime DatumKupovine { get; }
    public int Ocena { get; }
    public decimal Cena { get; }

    public KupovinaDTO(Kupovina k)
    {
        Isbn = k.Isbn;
        Naziv = k.Knjiga?.Naziv ?? "";
        DatumKupovine = k.DatumKupovine;
        Ocena = k.Ocena;
        Cena = k.Knjiga?.Cena ?? 0;
    }
}

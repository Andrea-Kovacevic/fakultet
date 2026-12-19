# Sajam knjiga - informacioni sistem uprave sajma knjiga

Projektni zadatak iz predmeta **Osnovi informacionih sistema i softverskog inženjerstva** (2025/2026).

Aplikacija je namenjena referentu sajma knjiga. U ovoj fazi (prva kontrolna tačka) implementirani su model podataka, serijalizacija i funkcionalnosti 8.1-8.4 (dodavanje, izmena, brisanje i prikaz entiteta) kroz konzolnu aplikaciju.

## Tim

| Student | Broj indeksa |
|---|---|
| [Maša Sredić, prvi student] | [RA55/2024] |
| [Andrea Kovačević, drugi student] | [RA61/2024] |

## Podela posla

### Prvi student: [Maša Sredić]
- `#posetilac`: `Posetilac`, `StatusClanstva`, `PosetilacController`, `PosetilacView`
- `#kupovina`: `Kupovina`, `KupovinaController`, `KupovinaView`
- `#izdavac`: `Izdavac`, `IzdavacController`, `IzdavacView`
- `#dodavanje_posetioca`, `#izmena_posetioca`, `#brisanje_posetioca`, `#prikaz_posetilaca`
- `#dodavanje_knjige`, `#izmena_knjige` (`KnjigaController2.cs`, `KnjigaView2.cs`)

- `#menu_bar`: Menu Bar u `MainWindow.xaml` + `MainWindow.MenuStatus.cs` (New, Save, Open, Close, Edit, Delete, About)
- `#status_bar`: Status Bar (datum, vreme, naziv aplikacije, naziv aktivnog taba)
- `#prikaz_posetilaca`, `#dodavanje_posetioca`, `#izmena_posetioca`, `#brisanje_posetioca`: `MainWindow.Posetioci.cs`, `Views/PosetilacWindow`, `DTO/PosetilacDTO`, `DTO/KupovinaDTO`
- `#dodavanje_knjige`, `#izmena_knjige`: `MainWindow.KnjigeForma.cs`, `Views/KnjigaWindow`
- `#izdavac`: `Views/IzdavaciWindow`, `DTO/IzdavacDTO`; Help > About: `Views/AboutWindow`

### Drugi student: [Andrea Kovačević]
- `#autor`: `Autor`, `AutorController`, `AutorView`
- `#knjiga`: `Knjiga`, `KnjigaController`, `KnjigaView`
- `#adresa`: `Adresa`
- `#dodavanje_autora`, `#izmena_autora`, `#brisanje_autora`, `#prikaz_autora`
- `#prikaz_knjiga`, `#brisanje_knjige`

- `#glavni_prozor`: `MainWindow.xaml.cs` (veličina 3/4 ekrana, centriranje, tabovi, usmeravanje komandi)
- `#toolbar`: Toolbar sa dugmadima (dodavanje, izmena, brisanje) i poljem za pretragu
- `#prikaz_autora`, `#dodavanje_autora`, `#izmena_autora`, `#brisanje_autora`: `MainWindow.Autori.cs`, `Views/AutorWindow`, `DTO/AutorDTO`
- `#prikaz_knjiga`, `#brisanje_knjige`: `MainWindow.Knjige.cs`, `DTO/KnjigaDTO`

### Zajedničko
- Skladištenje podataka: `DataContext`, `CSVStorage`
- Unos sa konzole: `ConsoleInput`
- Glavni meni: `Program.cs`

- Observer (`Core/Observer`), `DtoBase`, `App.xaml.cs`, `WpfClient.csproj`

## Tehnologije
- C# / .NET 10
- Serijalizacija: CSV, fajlovi se čuvaju u folderu `Data` pored izvršnog fajla
- Arhitektura: model, kontroler i prikaz (MVC)

## Arhitektura (MVC + Observer + DTO)
- **Model**: `Core/Models`, `DataContext` (podaci i serijalizacija u CSV).
- **Controller**: `Core/Controller` - jedini ulaz u poslovnu logiku; GUI ne pristupa modelu direktno.
- **View**: `WpfClient/MainWindow` i `WpfClient/Views` (XAML) - samo prikaz i reakcija na događaje.
- **Observer**: `DataContext.Commit()` nakon svake izmene obaveštava `Subject`-e; prozori se pretplaćuju preko `controller.Subscribe(...)` i u `Update()` osvežavaju tabele.
- **DTO**: `WpfClient/DTO` - klase koje GUI koristi umesto modela (INotifyPropertyChanged + validacija forme preko IDataErrorInfo; dugme "Potvrdi" je aktivno samo kada je `IsValid`).

## Struktura projekta
```
WpfClient/
  DTO/          DtoBase, PosetilacDTO, AutorDTO, KnjigaDTO, KupovinaDTO, IzdavacDTO
  Views/        PosetilacWindow, AutorWindow, KnjigaWindow, IzdavaciWindow, AboutWindow
  Commands/     AppCommands (komanda Edit)
  MainWindow.*  glavni prozor (podeljen u partial fajlove po studentima)
Core/
  Models/       klase modela (Posetilac, Autor, Knjiga, Kupovina, Izdavac, Adresa, StatusClanstva)
  Controller/   poslovna logika i validacija
  View/         konzolni prikaz i unos
  Storage/      čuvanje i učitavanje (CSV), povezivanje objekata
  Program.cs    ulazna tačka
```

## Pokretanje
1. Klonirati repozitorijum.
2. Otvoriti `.slnx` fajl u Visual Studiju.
3. Za grafički interfejs postaviti `WpfClient` kao Startup Project (konzolna verzija: `ConsoleClient`) i pokrenuti (F5).

Napomena: `WpfClient` i `ConsoleClient` čuvaju podatke u sopstvenom `Data` folderu pored izvršnog fajla.

Podaci se učitavaju pri pokretanju, a čuvaju se nakon svake izmene i pri izlasku iz aplikacije.

## Napomene
- Veza posetilac-adresa i autor-adresa je 1-1.
- Brisanje posetioca briše i njegove kupovine. Brisanje knjige briše njene kupovine i uklanja je sa lista želja. Brisanje autora nije dozvoljeno ako je jedini autor neke knjige.
- Šef izdavača mora biti autor sa najmanje 5 godina iskustva.
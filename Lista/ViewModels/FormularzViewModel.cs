using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lista.Models;
using Lista.Services;

namespace Lista.ViewModels;

public partial class FormularzViewModel : ObservableObject, IQueryAttributable
{
    private readonly FilmyBaza _baza;

    private int _id;

    [ObservableProperty]
    private string _tytulStrony = "Nowy film";

    public List<string> Rodzaje { get; } = new() { "Film", "Serial" };

    public List<string> Gatunki { get; } = new() { "Akcja", "Komedia", "Dramat", "Sci-fi", "Horror", "Animacja", "Dokument" };

    public List<string> Platformy { get; } = new() { "Netflix", "Max", "Disney+", "Prime Video", "Kino", "Inna" };

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ZapiszCommand))]
    private string _tytul = "";

    [ObservableProperty]
    private string _bladTytulu = "";

    [ObservableProperty]
    private string? _rodzaj;

    [ObservableProperty]
    private string? _gatunek;

    [ObservableProperty]
    private string? _platforma;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(ZapiszCommand))]
    private string _rokTekst = "";

    [ObservableProperty]
    private string _bladRoku = "";

    [ObservableProperty]
    private bool _obejrzane;

    [ObservableProperty]
    private DateTime _dataObejrzenia = DateTime.Today;

    [ObservableProperty]
    private int _ocena = 1;

    [ObservableProperty]
    private string _opinia = "";

    public FormularzViewModel(FilmyBaza baza)
    {
        _baza = baza;
        Sprawdz();
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (!query.TryGetValue("film", out var obiekt) || obiekt is not Film film)
            return;

        _id = film.Id;
        Tytul = film.Tytul;
        Rodzaj = film.Rodzaj;
        Gatunek = film.Gatunek;
        Platforma = film.Platforma;
        RokTekst = film.RokPremiery.ToString();
        Obejrzane = film.Obejrzane;
        DataObejrzenia = film.DataObejrzenia ?? DateTime.Today;
        Ocena = film.Ocena;
        Opinia = film.Opinia;
        TytulStrony = "Edycja";
    }

    partial void OnTytulChanged(string value) => Sprawdz();

    partial void OnRokTekstChanged(string value) => Sprawdz();

    private void Sprawdz()
    {
        BladTytulu = string.IsNullOrWhiteSpace(Tytul) ? "Podaj tytuł" : "";

        if (!int.TryParse(RokTekst, out int rok))
            BladRoku = "Wpisz rok cyframi, np. 2026";
        else if (rok < 1900 || rok > 2030)
            BladRoku = "Rok od 1900 do 2030";
        else
            BladRoku = "";
    }

    private bool MoznaZapisac() => BladTytulu == "" && BladRoku == "";

    [RelayCommand(CanExecute = nameof(MoznaZapisac))]
    private async Task Zapisz()
    {
        var film = new Film
        {
            Id = _id,
            Tytul = Tytul,
            Rodzaj = Rodzaj ?? "",
            Gatunek = Gatunek ?? "",
            Platforma = Platforma ?? "",
            RokPremiery = int.Parse(RokTekst),
            Obejrzane = Obejrzane,
            DataObejrzenia = DataObejrzenia,
            Ocena = Ocena,
            Opinia = Opinia
        };

        await _baza.ZapiszAsync(film);
        await Shell.Current.GoToAsync(_id == 0 ? ".." : "../..");
    }

    [RelayCommand]
    private async Task Anuluj()
    {
        await Shell.Current.GoToAsync("..");
    }
}

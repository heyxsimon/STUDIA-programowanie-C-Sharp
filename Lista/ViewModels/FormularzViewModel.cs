using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lista.Models;
using Lista.Services;

namespace Lista.ViewModels;

public partial class FormularzViewModel : ObservableObject, IQueryAttributable
{
    private readonly FilmyBaza _baza;

    private int _id;

    private string? _sciezkaZBazy;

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

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(MaZdjecie))]
    private string? _zdjecieSciezka;

    public bool MaZdjecie => !string.IsNullOrEmpty(ZdjecieSciezka);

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
        _sciezkaZBazy = film.ZdjecieSciezka;
        Tytul = film.Tytul;
        Rodzaj = film.Rodzaj;
        Gatunek = film.Gatunek;
        Platforma = film.Platforma;
        RokTekst = film.RokPremiery.ToString();
        Obejrzane = film.Obejrzane;
        DataObejrzenia = film.DataObejrzenia ?? DateTime.Today;
        Ocena = film.Ocena;
        Opinia = film.Opinia;
        ZdjecieSciezka = film.ZdjecieSciezka;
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

    [RelayCommand]
    private async Task ZrobZdjecie()
    {
        var zgoda = await Permissions.CheckStatusAsync<Permissions.Camera>();

        if (zgoda != PermissionStatus.Granted)
            zgoda = await Permissions.RequestAsync<Permissions.Camera>();

        if (zgoda != PermissionStatus.Granted)
        {
            if (Permissions.ShouldShowRationale<Permissions.Camera>())
            {
                await Shell.Current.DisplayAlert("Aparat", "Bez zgody na aparat możesz wybrać zdjęcie z galerii", "OK");
                return;
            }

            bool ustawienia = await Shell.Current.DisplayAlert(
                "Aparat",
                "Zgoda na aparat jest wyłączona na stałe. Włącz ją w ustawieniach albo wybierz zdjęcie z galerii.",
                "Ustawienia",
                "Anuluj");

            if (ustawienia)
                AppInfo.Current.ShowSettingsUI();

            return;
        }

        try
        {
            var zdjecie = await MediaPicker.Default.CapturePhotoAsync();
            if (zdjecie == null)
                return;

            await SkopiujZdjecie(zdjecie);
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Aparat", "Nie udało się zrobić zdjęcia", "OK");
        }
    }

    [RelayCommand]
    private async Task WybierzZdjecie()
    {
        try
        {
            var zdjecie = await MediaPicker.Default.PickPhotoAsync();
            if (zdjecie == null)
                return;

            await SkopiujZdjecie(zdjecie);
        }
        catch (Exception)
        {
            await Shell.Current.DisplayAlert("Zdjęcie", "Nie udało się wybrać zdjęcia z galerii", "OK");
        }
    }

    private async Task SkopiujZdjecie(FileResult zdjecie)
    {
        if (ZdjecieSciezka != _sciezkaZBazy)
            FilmyBaza.UsunPlik(ZdjecieSciezka);

        var nazwa = $"zdjecie_{DateTime.Now:yyyyMMdd_HHmmss}.jpg";
        var sciezka = Path.Combine(FileSystem.AppDataDirectory, nazwa);

        using (var zrodlo = await zdjecie.OpenReadAsync())
        using (var plik = File.Create(sciezka))
        {
            await zrodlo.CopyToAsync(plik);
        }

        ZdjecieSciezka = sciezka;
    }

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
            Opinia = Opinia,
            ZdjecieSciezka = ZdjecieSciezka
        };

        await _baza.ZapiszAsync(film);

        if (_sciezkaZBazy != ZdjecieSciezka)
            FilmyBaza.UsunPlik(_sciezkaZBazy);

        await Shell.Current.GoToAsync(_id == 0 ? ".." : "../..");
    }

    [RelayCommand]
    private async Task Anuluj()
    {
        if (ZdjecieSciezka != _sciezkaZBazy)
            FilmyBaza.UsunPlik(ZdjecieSciezka);

        await Shell.Current.GoToAsync("..");
    }
}

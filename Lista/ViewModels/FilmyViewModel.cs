using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lista.Models;
using Lista.Services;

namespace Lista.ViewModels;

public partial class FilmyViewModel : ObservableObject
{
    public ObservableCollection<Film> Filmy { get; } = new();

    [ObservableProperty]
    private int _liczbaFilmow;

    private readonly FilmyBaza _baza;

    public FilmyViewModel(FilmyBaza baza)
    {
        _baza = baza;
    }

    [RelayCommand]
    private async Task Wczytaj()
    {
        var filmy = await _baza.PobierzWszystkieAsync();

        Filmy.Clear();
        foreach (var film in filmy)
            Filmy.Add(film);

        LiczbaFilmow = Filmy.Count;
    }

    [RelayCommand]
    private async Task Dodaj()
    {
        await _baza.ZapiszAsync(new Film { Tytul = "Nowy film", Rodzaj = "Film", Gatunek = "Dramat", Platforma = "Kino", RokPremiery = 2026, Obejrzane = false, DataObejrzenia = null, Ocena = 0, Opinia = "" });
        await Wczytaj();
    }

    [RelayCommand]
    private async Task PokazSzczegoly(Film film)
    {
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}", new ShellNavigationQueryParameters { { "film", film } });
    }
}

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
        await Shell.Current.GoToAsync(nameof(FormularzPage));
    }

    [RelayCommand]
    private async Task LosujFilm()
    {
        if (Filmy.Count == 0)
            return;

        var film = Filmy[Random.Shared.Next(Filmy.Count)];
        await PokazSzczegoly(film);
    }

    [RelayCommand]
    private async Task PokazSzczegoly(Film film)
    {
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}", new ShellNavigationQueryParameters { { "film", film } });
    }
}

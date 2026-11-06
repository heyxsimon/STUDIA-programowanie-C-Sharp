using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lista.Models;

namespace Lista.ViewModels;

public partial class FilmyViewModel : ObservableObject
{
    public ObservableCollection<Film> Filmy { get; } = new()
    {
        new Film { Tytul = "Obsesja", Rodzaj = "Film", Gatunek="Horror", Platforma = "Kino", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 12), Ocena = 9, Opinia="dobry"},
        new Film { Tytul = "Spider-Man", Rodzaj = "Film", Gatunek="Akcja", Platforma = "Disney+", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 15), Ocena = 9, Opinia="dobry" }
    };

    [ObservableProperty]
    private int _liczbaFilmow;

    public FilmyViewModel()
    {
        LiczbaFilmow = Filmy.Count;
    }

    [RelayCommand]
    private void Dodaj()
    {
        Filmy.Add(new Film { Tytul = "Nowy film", Rodzaj = "Film", Gatunek = "Dramat", Platforma = "Kino", RokPremiery = 2026, Obejrzane = false, DataObejrzenia = null, Ocena = 0, Opinia = "" });
        LiczbaFilmow = Filmy.Count;
    }

    [RelayCommand]
    private async Task PokazSzczegoly(Film film)
    {
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}", new ShellNavigationQueryParameters { { "film", film } });
    }
}

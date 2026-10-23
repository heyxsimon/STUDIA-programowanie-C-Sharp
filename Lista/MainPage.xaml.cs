namespace Lista;
using System.Collections.ObjectModel;
using Lista.Models;

public partial class MainPage : ContentPage
{
    public ObservableCollection<Film> Film { get; } = new()
    {
        new Film { Tytul = "Obsesja", Rodzaj = "Film", Gatunek="Horror", Platforma = "Kino", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 12), Ocena = 9, Opinia="dobry"},
        new Film { Tytul = "Spider-Man", Rodzaj = "Film", Gatunek="Akcja", Platforma = "Disney+", RokPremiery = 2026, Obejrzane = true, DataObejrzenia = new DateTime(2026, 10, 15), Ocena = 9, Opinia="dobry" }
    };

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private async void OnRzeczWybrana(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.Count == 0)
            return;

        Film film = (Film)e.CurrentSelection[0];
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}", new ShellNavigationQueryParameters { { "film", film } });
        ((CollectionView)sender!).SelectedItem = null;
    }

    private void OnDodajClicked(object? sender, EventArgs e)
    {
        Film.Add(new Film { Tytul = "Nowy film", Rodzaj = "Film", Gatunek = "Dramat", Platforma = "Kino", RokPremiery = 2026, Obejrzane = false, DataObejrzenia = null, Ocena = 0, Opinia = "" });
    }
}

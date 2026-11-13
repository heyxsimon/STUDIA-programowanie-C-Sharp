using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Lista.Models;
using Lista.Services;

namespace Lista.ViewModels;

public partial class SzczegolyViewModel : ObservableObject, IQueryAttributable
{
    [ObservableProperty]
    private Film? _film;

    private readonly FilmyBaza _baza;

    public SzczegolyViewModel(FilmyBaza baza)
    {
        _baza = baza;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        Film = query["film"] as Film;
    }

    [RelayCommand]
    private async Task Usun()
    {
        if (Film == null)
            return;

        bool tak = await Shell.Current.DisplayAlert("Usunąć?", Film.Tytul, "Tak", "Nie");
        if (!tak)
            return;

        await _baza.UsunAsync(Film);
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task Wroc()
    {
        await Shell.Current.GoToAsync("..");
    }
}

using Lista.Models;

namespace Lista;

[QueryProperty(nameof(Film), "film")]
public partial class SzczegolyPage : ContentPage
{
    public Film Film { get; set; } = null!;

    public SzczegolyPage()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        BindingContext = Film;
    }
}
using Lista.ViewModels;

namespace Lista;

public partial class MainPage : ContentPage
{
    private readonly FilmyViewModel _viewModel;

    public MainPage(FilmyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.WczytajCommand.ExecuteAsync(null);
    }
}

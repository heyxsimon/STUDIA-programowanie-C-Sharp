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

        if (Accelerometer.Default.IsSupported && !Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.ShakeDetected += OnPotrzasniecie;
            Accelerometer.Default.Start(SensorSpeed.Game);
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();

        if (Accelerometer.Default.IsSupported && Accelerometer.Default.IsMonitoring)
        {
            Accelerometer.Default.Stop();
            Accelerometer.Default.ShakeDetected -= OnPotrzasniecie;
        }
    }

    private async void OnPotrzasniecie(object? sender, EventArgs e)
    {
        await _viewModel.LosujFilmCommand.ExecuteAsync(null);
    }
}

namespace Lista;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnKartaTapped(object? sender, TappedEventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(SzczegolyPage)}?id={e.Parameter}");
    }
}

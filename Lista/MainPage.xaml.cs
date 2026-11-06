using Lista.ViewModels;

namespace Lista;

public partial class MainPage : ContentPage
{
    public MainPage(FilmyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

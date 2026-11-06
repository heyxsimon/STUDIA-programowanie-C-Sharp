using Lista.ViewModels;

namespace Lista;

public partial class SzczegolyPage : ContentPage
{
    public SzczegolyPage(SzczegolyViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

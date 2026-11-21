using Lista.ViewModels;

namespace Lista;

public partial class FormularzPage : ContentPage
{
    public FormularzPage(FormularzViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

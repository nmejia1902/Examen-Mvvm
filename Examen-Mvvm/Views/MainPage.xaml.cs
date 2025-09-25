using Examen_Mvvm.ViewModels;

namespace Examen_Mvvm.Views;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

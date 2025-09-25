using Examen_Mvvm.Views;
using Examen_Mvvm.ViewModels;
using Examen_Mvvm.Services;

namespace Examen_Mvvm;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        var dialogService = new DialogService();
        var viewModel = new MainViewModel(dialogService);
        MainPage = new MainPage(viewModel);
    }
}
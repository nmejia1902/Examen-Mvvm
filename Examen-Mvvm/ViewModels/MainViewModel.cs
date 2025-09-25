using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Examen_Mvvm.Models;
using Examen_Mvvm.Services;

namespace Examen_Mvvm.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IDialogService _dialogService;

    public MainViewModel(IDialogService dialogService)
    {
        _dialogService = dialogService;
    }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    [NotifyPropertyChangedFor(nameof(DiscountPercentage))]
    [NotifyPropertyChangedFor(nameof(TotalAmount))]
    private string _product1 = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    [NotifyPropertyChangedFor(nameof(DiscountPercentage))]
    [NotifyPropertyChangedFor(nameof(TotalAmount))]
    private string _product2 = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Subtotal))]
    [NotifyPropertyChangedFor(nameof(DiscountPercentage))]
    [NotifyPropertyChangedFor(nameof(TotalAmount))]
    private string _product3 = string.Empty;

    public decimal Subtotal
    {
        get
        {
            if (decimal.TryParse(Product1, out decimal p1) &&
                decimal.TryParse(Product2, out decimal p2) &&
                decimal.TryParse(Product3, out decimal p3))
            {
                return p1 + p2 + p3;
            }
            return 0m;
        }
    }

    public decimal DiscountPercentage
    {
        get
        {
            return DiscountCalculator.CalculateDiscountPercentage(Subtotal);
        }
    }

    public decimal TotalAmount
    {
        get
        {
            decimal discountAmount = DiscountCalculator.CalculateDiscountAmount(Subtotal, DiscountPercentage);
            return DiscountCalculator.CalculateTotal(Subtotal, discountAmount);
        }
    }

    [RelayCommand]
    private void Calculate()
    {
        try
        {
            if (string.IsNullOrWhiteSpace(Product1) ||
                string.IsNullOrWhiteSpace(Product2) ||
                string.IsNullOrWhiteSpace(Product3))
            {
                _dialogService.ShowAlertAsync("Error", "Por favor, complete todos los campos.");
                return;
            }

            if (!decimal.TryParse(Product1, out decimal p1) ||
                !decimal.TryParse(Product2, out decimal p2) ||
                !decimal.TryParse(Product3, out decimal p3))
            {
                _dialogService.ShowAlertAsync("Error", "Por favor, ingrese valores numericos validos.");
                return;
            }

            if (p1 < 0 || p2 < 0 || p3 < 0)
            {
                _dialogService.ShowAlertAsync("Error", "Los valores no pueden ser negativos.");
                return;
            }
            OnPropertyChanged(nameof(Subtotal));
            OnPropertyChanged(nameof(DiscountPercentage));
            OnPropertyChanged(nameof(TotalAmount));

        }
        catch (Exception ex)
        {
            _dialogService.ShowAlertAsync("Error", $"Ocurrio un error: {ex.Message}");
        }
    }

    [RelayCommand]
    private void Clear()
    {
        Product1 = string.Empty;
        Product2 = string.Empty;
        Product3 = string.Empty;

        OnPropertyChanged(nameof(Subtotal));
        OnPropertyChanged(nameof(DiscountPercentage));
        OnPropertyChanged(nameof(TotalAmount));
    }
}
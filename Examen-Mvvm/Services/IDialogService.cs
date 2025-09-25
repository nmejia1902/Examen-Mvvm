namespace Examen_Mvvm.Services;

public interface IDialogService
{
    Task ShowAlertAsync(string title, string message, string cancel = "OK");
}

public class DialogService : IDialogService
{
    public async Task ShowAlertAsync(string title, string message, string cancel = "OK")
    {
        await Application.Current.MainPage.DisplayAlert(title, message, cancel);
    }
}

using EverAfter.Mobile.Services;
using System.ComponentModel.DataAnnotations;

namespace EverAfter.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;
    private bool _isLoading;

    public LoginPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnLoginClicked(object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        ErrorLabel.IsVisible = false;

        string email = EmailEntry.Text?.Trim() ?? string.Empty;
        string password = PasswordEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email))
        {
            ShowError("Introduceți adresa de email.");
            return;
        }

        if (!new EmailAddressAttribute().IsValid(email))
        {
            ShowError("Introduceți o adresă de email validă.");
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            ShowError("Introduceți parola.");
            return;
        }

        try
        {
            _isLoading = true;
            LoginButton.IsEnabled = false;
            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            bool success = await _authService.LoginAsync(
                email, password);

            if (success)
            {
                PasswordEntry.Text = string.Empty;

                if (Window != null)
                {
                    Window.Page = new AppShell();
                }
            }
            else
            {
                ShowError(
                    "Datele de autentificare sunt incorecte sau contul nu are acces.");
            }
        }
        catch (HttpRequestException)
        {
            ShowError(
                "Nu s-a putut realiza conexiunea cu serverul. Verificați dacă aplicația web este pornită.");
        }
        catch (TaskCanceledException)
        {
            ShowError(
                "Serverul nu a răspuns în timp util. Încercați din nou.");
        }
        catch (Exception)
        {
            ShowError(
                "A apărut o eroare la autentificare. Încercați din nou.");
        }
        finally
        {
            _isLoading = false;
            LoginButton.IsEnabled = true;
            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }
}
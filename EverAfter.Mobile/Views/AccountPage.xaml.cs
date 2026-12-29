using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;

namespace EverAfter.Mobile.Views;

public partial class AccountPage : ContentPage
{
    private AuthService? _authService;
    private bool _isLoading;

    public AccountPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadProfileAsync();
    }

    private async Task LoadProfileAsync()
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            _isLoading = true;

            LoadingIndicator.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            ProfileSection.IsVisible = false;
            MessageLabel.IsVisible = false;
            LogoutButton.IsEnabled = false;

            var services =
                Application.Current?.Handler?.MauiContext?.Services;

            if (services == null)
            {
                ShowMessage(
                    "Serviciile aplicației nu sunt disponibile.");

                return;
            }

            _authService =
                services.GetRequiredService<AuthService>();

            var profile =
                await _authService.GetProfileAsync();

            FullNameLabel.Text = profile.FullName;
            FirstNameLabel.Text = profile.FirstName;
            LastNameLabel.Text = profile.LastName;
            EmailLabel.Text = profile.Email;
            RoleLabel.Text = profile.Role;

            var firstInitial =
                string.IsNullOrWhiteSpace(profile.FirstName)
                    ? ""
                    : profile.FirstName.Trim()[0].ToString();

            var lastInitial =
                string.IsNullOrWhiteSpace(profile.LastName)
                    ? ""
                    : profile.LastName.Trim()[0].ToString();

            InitialsLabel.Text =
                (firstInitial + lastInitial).ToUpperInvariant();

            ProfileSection.IsVisible = true;
        }
        catch (UnauthorizedAccessException)
        {
            await DisplayAlertAsync(
                "Sesiune expirată",
                "Te rugăm să te autentifici din nou.",
                "OK");

            ReturnToLogin();
        }
        catch (HttpRequestException)
        {
            ShowMessage(
                "Nu s-a putut încărca profilul de pe server.");
        }
        catch (TaskCanceledException)
        {
            ShowMessage(
                "Serverul nu a răspuns în timp util.");
        }
        catch (Exception)
        {
            ShowMessage(
                "A apărut o eroare la încărcarea profilului.");
        }
        finally
        {
            _isLoading = false;

            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;

            LogoutButton.IsEnabled = _authService != null;
        }
    }

    private async void OnLogoutClicked(
        object? sender, EventArgs e)
    {
        if (_authService == null || _isLoading)
        {
            return;
        }

        var confirm = await DisplayAlertAsync(
            "Deconectare",
            "Sigur dorești să te deconectezi?",
            "Da",
            "Renunță");

        if (!confirm)
        {
            return;
        }

        ReturnToLogin();
    }

    private void ReturnToLogin()
    {
        if (_authService == null || Window == null)
        {
            return;
        }

        _authService.Logout();

        Window.Page = new LoginPage(_authService);
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }
}
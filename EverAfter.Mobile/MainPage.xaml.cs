using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Net;

namespace EverAfter.Mobile;

public partial class MainPage : ContentPage
{
    private bool _isLoading;

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadWeddingAsync();
    }

    private async Task LoadWeddingAsync()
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

            MessageLabel.IsVisible = false;
            WeddingSection.IsVisible = false;

            var services = Application.Current?.Handler?.MauiContext?.Services;
            if (services == null)
            {
                ShowMessage("Serviciile aplicației nu sunt disponibile.");
                return;
            }

            var weddingService =
                services.GetRequiredService<WeddingService>();

            var weddings = await weddingService.GetWeddingsAsync();

            var wedding = weddings
                .Where(w => w.WeddingDate.Date >= DateTime.Today)
                .OrderBy(w => w.WeddingDate)
                .FirstOrDefault();

            wedding ??= weddings
                .OrderByDescending(w => w.WeddingDate)
                .FirstOrDefault();

            if (wedding == null)
            {
                ShowMessage(
                    "Momentan nu ai o nuntă asociată contului tău.");

                return;
            }

            var culture = CultureInfo.GetCultureInfo("ro-RO");

            BrideLabel.Text = wedding.BrideName;
            GroomLabel.Text = wedding.GroomName;

            WeddingDateLabel.Text = wedding.WeddingDate
                .ToString("dd MMMM yyyy", culture);

            BudgetLabel.Text =
                wedding.Budget.ToString("N2", culture) + " lei";

            if (wedding.DaysRemaining > 0)
            {
                CountdownTitleLabel.Text = "PÂNĂ LA MARELE DA";

                DaysLabel.Text =
                    wedding.DaysRemaining.ToString();

                DaysTextLabel.Text =
                    wedding.DaysRemaining == 1
                    ? "zi rămasă"
                    : "zile rămase";
            }
            else if (wedding.DaysRemaining == 0)
            {
                CountdownTitleLabel.Text = "ASTĂZI";

                DaysLabel.Text = "♡";

                DaysTextLabel.Text =
                    "Este ziua cea mare!";
            }
            else
            {
                CountdownTitleLabel.Text = "EVER AFTER";

                DaysLabel.Text = "♡";

                DaysTextLabel.Text = "Casă de piatră!";
            }

            WeddingSection.IsVisible = true;
        }
        catch (UnauthorizedAccessException)
        {
            ShowMessage(
                "Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            ShowMessage(
                "Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (HttpRequestException)
        {
            ShowMessage(
                "Nu s-a putut realiza conexiunea cu serverul.");
        }
        catch (TaskCanceledException)
        {
            ShowMessage(
                "Serverul nu a răspuns în timp util.");
        }
        catch (Exception)
        {
            ShowMessage(
                "A apărut o eroare la încărcarea datelor.");
        }
        finally
        {
            _isLoading = false;

            LoadingIndicator.IsVisible = false;
            LoadingIndicator.IsRunning = false;
        }
    }

    private async void OnWeddingClicked(
        object? sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//WeddingPage");
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }
}
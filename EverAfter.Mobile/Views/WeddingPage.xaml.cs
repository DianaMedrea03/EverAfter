using EverAfter.Mobile.Models;
using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Net;
using Location = EverAfter.Mobile.Models.Location;

namespace EverAfter.Mobile.Views;

public partial class WeddingPage : ContentPage
{
    private WeddingService _weddingService = null!;
    private LocationService _locationService = null!;

    private List<Wedding> _weddings = new();
    private List<Location> _locations = new();

    private Wedding? _selectedWedding;
    private bool _isLoading;
    private bool _updatingPicker;

    public WeddingPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadDataAsync();
    }

    private async Task LoadDataAsync(int? selectedId = null)
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoading(true);

            var services = Application.Current?.Handler?.MauiContext?.Services;
            if (services == null)
            {
                throw new InvalidOperationException();
            }

            _weddingService =
                services.GetRequiredService<WeddingService>();

            _locationService =
                services.GetRequiredService<LocationService>();

            _locations = await _locationService.GetLocationsAsync();

            _weddings = await _weddingService.GetWeddingsAsync();

            _updatingPicker = true;

            LocationPicker.ItemsSource = _locations;
            WeddingPicker.ItemsSource = _weddings;

            WeddingPicker.IsVisible = _weddings.Count > 0;

            var wedding = _weddings
                .FirstOrDefault(w => w.ID == selectedId);

            wedding ??= _weddings
                .Where(w => w.WeddingDate.Date >= DateTime.Today)
                .OrderBy(w => w.WeddingDate)
                .FirstOrDefault();

            wedding ??= _weddings
                .OrderByDescending(w => w.WeddingDate)
                .FirstOrDefault();

            WeddingPicker.SelectedItem = wedding;

            if (wedding != null)
            {
                DisplayWedding(wedding);
            }
            else
            {
                ClearForm();
            }

            WeddingContent.IsVisible = true;
        }
        catch (Exception ex)
        {
            WeddingContent.IsVisible = false;

            await ShowErrorAsync(ex);
        }
        finally
        {
            _updatingPicker = false;
            SetLoading(false);
        }
    }

    private void DisplayWedding(Wedding wedding)
    {
        _selectedWedding = wedding;

        BrideEntry.Text = wedding.BrideName;
        GroomEntry.Text = wedding.GroomName;

        WeddingDatePicker.Date = wedding.WeddingDate.Date;

        BudgetEntry.Text = wedding.Budget.ToString(
            "0.##", CultureInfo.InvariantCulture);

        LocationPicker.SelectedItem = _locations
            .FirstOrDefault(l => l.ID == wedding.LocationID);

        FormTitleLabel.Text = "Detaliile nunții";

        SaveButton.Text = "Salvează modificările";

        DeleteButton.IsVisible = true;
    }

    private void OnWeddingSelected(object? sender, EventArgs e)
    {
        if (_updatingPicker)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is Wedding wedding)
        {
            DisplayWedding(wedding);
        }
    }

    private void OnAddClicked(object? sender, EventArgs e)
    {
        ClearForm();
    }

    private void ClearForm()
    {
        _selectedWedding = null;

        WeddingPicker.SelectedIndex = -1;

        BrideEntry.Text = string.Empty;
        GroomEntry.Text = string.Empty;

        WeddingDatePicker.Date = DateTime.Today.AddDays(1);

        BudgetEntry.Text = string.Empty;

        LocationPicker.SelectedIndex = -1;

        FormTitleLabel.Text = "Adaugă nuntă";

        SaveButton.Text = "Salvează nunta";

        DeleteButton.IsVisible = false;
    }

    private async void OnSaveClicked(object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        if (string.IsNullOrWhiteSpace(BrideEntry.Text))
        {
            await DisplayAlertAsync(
                "Validare",
                "Introduceți numele miresei.",
                "OK");

            return;
        }

        if (string.IsNullOrWhiteSpace(GroomEntry.Text))
        {
            await DisplayAlertAsync(
                "Validare",
                "Introduceți numele mirelui.",
                "OK");

            return;
        }

        if (WeddingDatePicker.Date is not DateTime selectedDate)
        {
            await DisplayAlertAsync(
                "Validare",
                "Selectați data nunții.",
                "OK");

            return;
        }

        if (selectedDate.Date <= DateTime.Today &&
            (_selectedWedding == null ||
             selectedDate.Date != _selectedWedding.WeddingDate.Date))
        {
            await DisplayAlertAsync(
                "Validare",
                "Data nunții trebuie să fie în viitor.",
                "OK");

            return;
        }

        string budgetText = BudgetEntry.Text?
            .Trim()
            .Replace(',', '.') ?? string.Empty;

        if (!decimal.TryParse(
                budgetText,
                NumberStyles.AllowDecimalPoint,
                CultureInfo.InvariantCulture,
                out decimal budget) ||
            budget < 1 ||
            budget > 10000000 ||
            decimal.Round(budget, 2) != budget)
        {
            await DisplayAlertAsync(
                "Validare",
                "Introduceți un buget între 1 și 10.000.000 lei, cu maximum două zecimale.",
                "OK");

            return;
        }

        if (LocationPicker.SelectedItem is not Location location)
        {
            await DisplayAlertAsync(
                "Validare",
                "Selectați o locație.",
                "OK");

            return;
        }

        var wedding = new Wedding
        {
            ID = _selectedWedding?.ID ?? 0,
            BrideName = BrideEntry.Text.Trim(),
            GroomName = GroomEntry.Text.Trim(),
            WeddingDate = selectedDate.Date,
            Budget = budget,
            LocationID = location.ID
        };

        try
        {
            SetLoading(true);

            if (_selectedWedding == null)
            {
                await _weddingService.AddWeddingAsync(wedding);

                await DisplayAlertAsync(
                    "Succes",
                    "Nunta a fost adăugată cu succes.",
                    "OK");
            }
            else
            {
                await _weddingService.UpdateWeddingAsync(wedding);

                await DisplayAlertAsync(
                    "Succes",
                    "Nunta a fost modificată cu succes.",
                    "OK");
            }
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
            return;
        }
        finally
        {
            SetLoading(false);
        }

        await LoadDataAsync(
            wedding.ID == 0 ? null : wedding.ID);
    }

    private async void OnDeleteClicked(
        object? sender, EventArgs e)
    {
        if (_selectedWedding == null || _isLoading)
        {
            return;
        }

        var wedding = _selectedWedding;

        bool confirm = await DisplayAlertAsync(
            "Confirmare ștergere",
            $"Sigur dorești să ștergi nunta {wedding.CoupleName}?",
            "Șterge",
            "Anulează");

        if (!confirm)
        {
            return;
        }

        try
        {
            SetLoading(true);

            await _weddingService.DeleteWeddingAsync(wedding.ID);

            await DisplayAlertAsync(
                "Succes",
                "Nunta a fost ștearsă cu succes.",
                "OK");
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
            return;
        }
        finally
        {
            SetLoading(false);
        }

        await LoadDataAsync();
    }

    private void SetLoading(bool value)
    {
        _isLoading = value;

        LoadingIndicator.IsRunning = value;
        LoadingIndicator.IsVisible = value;

        WeddingContent.IsEnabled = !value;
    }

    private async Task ShowErrorAsync(Exception ex)
    {
        string message = ex switch
        {
            UnauthorizedAccessException =>
                "Sesiunea a expirat. Autentificați-vă din nou.",

            HttpRequestException
            {
                StatusCode: HttpStatusCode.Unauthorized
            } =>
                "Sesiunea a expirat. Autentificați-vă din nou.",

            HttpRequestException
            {
                StatusCode: HttpStatusCode.Conflict
            } conflict =>
                conflict.Message.Trim('"'),

            HttpRequestException
            {
                StatusCode: HttpStatusCode.BadRequest
            } =>
                "Verificați datele introduse.",

            HttpRequestException
            {
                StatusCode: HttpStatusCode.NotFound
            } =>
                "Înregistrarea nu a fost găsită.",

            HttpRequestException =>
                "Nu s-a putut realiza conexiunea cu serverul.",

            TaskCanceledException =>
                "Serverul nu a răspuns în timp util.",

            _ =>
                "A apărut o eroare. Încercați din nou."
        };

        await DisplayAlertAsync("Eroare", message, "OK");
    }
}
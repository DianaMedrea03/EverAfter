using EverAfter.Mobile.Models;
using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace EverAfter.Mobile.Views;

public partial class GuestsPage : ContentPage
{
    private WeddingService? _weddingService;
    private GuestService? _guestService;
    private WeddingTableService? _tableService;

    private bool _isLoading;
    private bool _updatingPicker;

    public GuestsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        if (_isLoading)
        {
            return;
        }

        try
        {
            SetLoading(true);

            MessageLabel.IsVisible = false;

            var services =
                Application.Current?.Handler?.MauiContext?.Services;

            if (services == null)
            {
                ShowMessage("Serviciile aplicației nu sunt disponibile.");
                return;
            }

            _weddingService =
                services.GetRequiredService<WeddingService>();

            _guestService =
                services.GetRequiredService<GuestService>();

            _tableService =
                services.GetRequiredService<WeddingTableService>();

            var previousId =
                (WeddingPicker.SelectedItem as Wedding)?.ID;

            var weddings =
                await _weddingService.GetWeddingsAsync();

            _updatingPicker = true;

            WeddingPicker.ItemsSource = weddings;

            if (weddings.Count == 0)
            {
                WeddingPicker.SelectedIndex = -1;

                ClearGuests();

                ShowMessage(
                    "Momentan nu ai o nuntă asociată contului tău.");

                return;
            }

            var selectedWedding = weddings
                .FirstOrDefault(w => w.ID == previousId);

            selectedWedding ??= weddings
                .Where(w => w.WeddingDate.Date >= DateTime.Today)
                .OrderBy(w => w.WeddingDate)
                .FirstOrDefault();

            selectedWedding ??= weddings
                .OrderByDescending(w => w.WeddingDate)
                .First();

            WeddingPicker.SelectedItem = selectedWedding;

            _updatingPicker = false;

            await LoadGuestsAsync(selectedWedding.ID);
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
        finally
        {
            _updatingPicker = false;
            SetLoading(false);
        }
    }

    private async Task LoadGuestsAsync(int weddingId)
    {
        if (_guestService == null || _tableService == null)
        {
            return;
        }

        ClearGuests();

        MessageLabel.IsVisible = false;

        var guestsTask =
            _guestService.GetGuestsAsync(weddingId);

        var tablesTask =
            _tableService.GetTablesAsync(weddingId);

        await Task.WhenAll(guestsTask, tablesTask);

        var guests = await guestsTask;
        var tables = await tablesTask;

        var tableNumbers = tables.ToDictionary(
            t => t.ID,
            t => t.TableNumber);

        foreach (var guest in guests)
        {
            if (guest.WeddingTableID.HasValue &&
                tableNumbers.TryGetValue(
                    guest.WeddingTableID.Value,
                    out var number))
            {
                guest.TableDisplay = $"Masa {number}";
            }
            else
            {
                guest.TableDisplay = "Fără masă";
            }
        }

        GuestsCollection.ItemsSource = guests
            .OrderBy(g => g.FullName)
            .ToList();

        TotalGuestsLabel.Text = guests.Count.ToString();

        ConfirmedLabel.Text = guests
            .Count(g => g.ConfirmationStatus == "Confirmat")
            .ToString();

        PendingLabel.Text = guests
            .Count(g => g.ConfirmationStatus == "Neconfirmat")
            .ToString();

        if (guests.Count == 0)
        {
            ShowMessage("Nu ai adăugat încă niciun invitat.");
        }
    }

    private async void OnWeddingSelected(
        object? sender, EventArgs e)
    {
        if (_updatingPicker || _isLoading)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is not Wedding wedding)
        {
            return;
        }

        try
        {
            SetLoading(true);

            await LoadGuestsAsync(wedding.ID);
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void OnAddClicked(
        object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is not Wedding wedding)
        {
            ShowMessage("Selectează o nuntă.");
            return;
        }

        await Navigation.PushModalAsync(
            new GuestFormPage(wedding.ID));
    }

    private async void OnEditClicked(
        object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        if (sender is not Button button ||
            button.BindingContext is not Guest guest)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is not Wedding wedding)
        {
            return;
        }

        await Navigation.PushModalAsync(
            new GuestFormPage(wedding.ID, guest));
    }

    private async void OnDeleteClicked(
        object? sender, EventArgs e)
    {
        if (_isLoading || _guestService == null)
        {
            return;
        }

        if (sender is not Button button ||
            button.BindingContext is not Guest guest)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is not Wedding wedding)
        {
            return;
        }

        var confirm = await DisplayAlertAsync(
            "Ștergere invitat",
            $"Sigur dorești să ștergi invitatul {guest.FullName}?",
            "Șterge",
            "Renunță");

        if (!confirm)
        {
            return;
        }

        try
        {
            SetLoading(true);

            await _guestService.DeleteGuestAsync(guest.ID);

            await LoadGuestsAsync(wedding.ID);

            await DisplayAlertAsync(
                "Succes",
                "Invitatul a fost șters.",
                "OK");
        }
        catch (Exception ex)
        {
            HandleError(ex);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void ClearGuests()
    {
        GuestsCollection.ItemsSource = null;

        TotalGuestsLabel.Text = "0";
        ConfirmedLabel.Text = "0";
        PendingLabel.Text = "0";
    }

    private void SetLoading(bool value)
    {
        _isLoading = value;

        LoadingIndicator.IsVisible = value;
        LoadingIndicator.IsRunning = value;

        WeddingPicker.IsEnabled = !value;

        AddButton.IsEnabled =
            !value && WeddingPicker.SelectedItem is Wedding;

        GuestsCollection.IsEnabled = !value;
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
    }

    private void HandleError(Exception ex)
    {
        if (ex is UnauthorizedAccessException ||
            ex is HttpRequestException
            {
                StatusCode: HttpStatusCode.Unauthorized
            })
        {
            ShowMessage(
                "Sesiunea a expirat. Autentificați-vă din nou.");
        }
        else if (ex is TaskCanceledException)
        {
            ShowMessage(
                "Serverul nu a răspuns în timp util.");
        }
        else if (ex is HttpRequestException)
        {
            ShowMessage(
                "Nu s-a putut realiza conexiunea cu serverul.");
        }
        else
        {
            ShowMessage(
                "A apărut o eroare la gestionarea invitaților.");
        }
    }
}
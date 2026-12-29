using EverAfter.Mobile.Models;
using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Text.RegularExpressions;

namespace EverAfter.Mobile.Views;

public partial class GuestFormPage : ContentPage
{
    private readonly int _weddingId;
    private readonly Guest? _guest;

    private GuestService? _guestService;
    private WeddingTableService? _tableService;

    private List<WeddingTable> _tables = new();

    private bool _isLoading;
    private bool _initialized;

    public GuestFormPage(int weddingId, Guest? guest = null)
    {
        InitializeComponent();

        _weddingId = weddingId;
        _guest = guest;

        StatusPicker.ItemsSource = new List<string>
        {
            "Neconfirmat",
            "Confirmat",
            "Refuzat"
        };

        MenuPicker.ItemsSource = new List<string>
        {
            "Normal",
            "Vegetarian",
            "Copii"
        };

        StatusPicker.SelectedIndex = 0;
        MenuPicker.SelectedIndex = 0;

        if (_guest != null)
        {
            PageTitleLabel.Text = "Modifică invitat";
            SaveButton.Text = "Salvează modificările";

            FullNameEntry.Text = _guest.FullName;
            PhoneEntry.Text = _guest.Phone;

            StatusPicker.SelectedItem =
                _guest.ConfirmationStatus;

            MenuPicker.SelectedItem =
                _guest.MenuType;
        }
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!_initialized && !_isLoading)
        {
            await LoadTablesAsync();
        }
    }

    private async Task LoadTablesAsync()
    {
        try
        {
            SetLoading(true);

            var services =
                Application.Current?.Handler?.MauiContext?.Services;

            if (services == null)
            {
                ShowError("Serviciile aplicației nu sunt disponibile.");
                return;
            }

            _guestService =
                services.GetRequiredService<GuestService>();

            _tableService =
                services.GetRequiredService<WeddingTableService>();

            var tables =
                await _tableService.GetTablesAsync(_weddingId);

            _tables = tables
                .Where(t => t.AvailableSeats > 0 ||
                    t.ID == _guest?.WeddingTableID)
                .OrderBy(t => t.TableNumber)
                .ToList();

            TablePicker.Items.Clear();
            TablePicker.Items.Add("Fără masă");

            foreach (var table in _tables)
            {
                TablePicker.Items.Add(
                    $"Masa {table.TableNumber} - " +
                    $"{table.AvailableSeats} locuri libere");
            }

            TablePicker.SelectedIndex = 0;

            if (_guest?.WeddingTableID != null)
            {
                var index = _tables.FindIndex(
                    t => t.ID == _guest.WeddingTableID);

                if (index >= 0)
                {
                    TablePicker.SelectedIndex = index + 1;
                }
                else
                {
                    ShowError("Masa invitatului nu mai este disponibilă.");
                    return;
                }
            }

            _initialized = true;
        }
        catch (UnauthorizedAccessException)
        {
            ShowError("Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            ShowError("Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (Exception)
        {
            ShowError("Nu s-au putut încărca mesele.");
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void OnSaveClicked(
        object? sender, EventArgs e)
    {
        if (_isLoading || !_initialized || _guestService == null)
        {
            return;
        }

        ErrorLabel.IsVisible = false;

        var fullName = FullNameEntry.Text?.Trim();
        var phone = PhoneEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(fullName))
        {
            ShowError("Numele invitatului este obligatoriu.");
            return;
        }

        if (!string.IsNullOrWhiteSpace(phone) &&
            !Regex.IsMatch(phone, @"^0[0-9]{9}$"))
        {
            ShowError(
                "Numărul de telefon trebuie să conțină 10 cifre și să înceapă cu 0.");

            return;
        }

        if (StatusPicker.SelectedItem is not string status)
        {
            ShowError("Selectați statusul confirmării.");
            return;
        }

        if (MenuPicker.SelectedItem is not string menu)
        {
            ShowError("Selectați tipul meniului.");
            return;
        }

        int? tableId = null;

        if (TablePicker.SelectedIndex > 0)
        {
            tableId =
                _tables[TablePicker.SelectedIndex - 1].ID;
        }

        var guest = new Guest
        {
            ID = _guest?.ID ?? 0,
            FullName = fullName,
            Phone = string.IsNullOrWhiteSpace(phone)
                ? null
                : phone,
            ConfirmationStatus = status,
            MenuType = menu,
            WeddingID = _weddingId,
            WeddingTableID = tableId
        };

        try
        {
            SetLoading(true);

            if (_guest == null)
            {
                await _guestService.AddGuestAsync(guest);
            }
            else
            {
                await _guestService.UpdateGuestAsync(guest);
            }

            await DisplayAlertAsync(
                "Succes",
                _guest == null
                    ? "Invitatul a fost adăugat."
                    : "Invitatul a fost modificat.",
                "OK");

            await Navigation.PopModalAsync();
        }
        catch (UnauthorizedAccessException)
        {
            ShowError("Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Unauthorized)
        {
            ShowError("Sesiunea a expirat. Autentificați-vă din nou.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.Conflict)
        {
            ShowError("Masa selectată nu mai are locuri disponibile.");
        }
        catch (HttpRequestException ex)
            when (ex.StatusCode == HttpStatusCode.BadRequest)
        {
            ShowError("Verificați datele introduse și masa selectată.");
        }
        catch (HttpRequestException)
        {
            ShowError("Nu s-a putut realiza conexiunea cu serverul.");
        }
        catch (TaskCanceledException)
        {
            ShowError("Serverul nu a răspuns în timp util.");
        }
        catch (Exception)
        {
            ShowError("A apărut o eroare la salvarea invitatului.");
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void OnCancelClicked(
        object? sender, EventArgs e)
    {
        if (!_isLoading)
        {
            await Navigation.PopModalAsync();
        }
    }

    private void ShowError(string message)
    {
        ErrorLabel.Text = message;
        ErrorLabel.IsVisible = true;
    }

    private void SetLoading(bool value)
    {
        _isLoading = value;

        LoadingIndicator.IsVisible = value;
        LoadingIndicator.IsRunning = value;

        SaveButton.IsEnabled = !value && _initialized;
        CancelButton.IsEnabled = !value;

        FullNameEntry.IsEnabled = !value;
        PhoneEntry.IsEnabled = !value;
        StatusPicker.IsEnabled = !value;
        MenuPicker.IsEnabled = !value;
        TablePicker.IsEnabled = !value;
    }
}
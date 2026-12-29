using EverAfter.Mobile.Models;
using EverAfter.Mobile.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Net;

namespace EverAfter.Mobile.Views;

public partial class WeddingTablesPage : ContentPage
{
    private WeddingService _weddingService = null!;
    private WeddingTableService _tableService = null!;

    private List<Wedding> _weddings = new();
    private List<WeddingTable> _tables = new();

    private bool _isLoading;
    private bool _updatingPicker;

    public WeddingTablesPage()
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

            var services = Application.Current?.Handler?.MauiContext?.Services;
            if (services == null)
            {
                throw new InvalidOperationException();
            }

            _weddingService =
                services.GetRequiredService<WeddingService>();

            _tableService =
                services.GetRequiredService<WeddingTableService>();

            var previousId =
                (WeddingPicker.SelectedItem as Wedding)?.ID;

            _weddings = await _weddingService.GetWeddingsAsync();

            _updatingPicker = true;

            WeddingPicker.ItemsSource = _weddings;

            var wedding = _weddings
                .FirstOrDefault(w => w.ID == previousId);

            wedding ??= _weddings
                .Where(w => w.WeddingDate.Date >= DateTime.Today)
                .OrderBy(w => w.WeddingDate)
                .FirstOrDefault();

            wedding ??= _weddings
                .OrderByDescending(w => w.WeddingDate)
                .FirstOrDefault();

            WeddingPicker.SelectedItem = wedding;

            if (wedding == null)
            {
                ClearTables();
                ShowMessage("Nu ai nicio nuntă asociată contului.");
                return;
            }

            await LoadTablesAsync(wedding.ID);
        }
        catch (Exception ex)
        {
            ClearTables();
            await ShowErrorAsync(ex);
        }
        finally
        {
            _updatingPicker = false;
            SetLoading(false);
        }
    }

    private async Task LoadTablesAsync(int weddingId)
    {
        ClearTables();

        _tables = await _tableService.GetTablesAsync(weddingId);

        TablesCollection.ItemsSource = _tables;

        TotalTablesLabel.Text = _tables.Count.ToString();

        TotalSeatsLabel.Text = _tables
            .Sum(t => t.Capacity)
            .ToString();

        AvailableSeatsLabel.Text = _tables
            .Sum(t => t.AvailableSeats)
            .ToString();

        if (_tables.Count == 0)
        {
            ShowMessage("Nu există mese înregistrate momentan.");
        }
        else
        {
            MessageLabel.IsVisible = false;
        }
    }

    private void ClearTables()
    {
        _tables = new List<WeddingTable>();

        TablesCollection.ItemsSource = _tables;

        TotalTablesLabel.Text = "0";
        TotalSeatsLabel.Text = "0";
        AvailableSeatsLabel.Text = "0";

        MessageLabel.IsVisible = false;
    }

    private async void OnWeddingSelected(
        object? sender, EventArgs e)
    {
        if (_updatingPicker || _isLoading)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is Wedding wedding)
        {
            try
            {
                SetLoading(true);

                await LoadTablesAsync(wedding.ID);
            }
            catch (Exception ex)
            {
                await ShowErrorAsync(ex);
            }
            finally
            {
                SetLoading(false);
            }
        }
    }

    private async void OnAddClicked(
        object? sender, EventArgs e)
    {
        await SaveTableAsync(null);
    }

    private async void OnEditClicked(
        object? sender, EventArgs e)
    {
        if (sender is Button button &&
            button.BindingContext is WeddingTable table)
        {
            await SaveTableAsync(table);
        }
    }

    private async Task SaveTableAsync(WeddingTable? table)
    {
        if (_isLoading)
        {
            return;
        }

        if (WeddingPicker.SelectedItem is not Wedding wedding)
        {
            await DisplayAlertAsync(
                "Validare",
                "Selectați o nuntă.",
                "OK");

            return;
        }

        string title = table == null
            ? "Adaugă masă"
            : "Modifică masa";

        string? numberText = await DisplayPromptAsync(
            title,
            "Introduceți numărul mesei:",
            accept: "Continuă",
            cancel: "Anulează",
            keyboard: Keyboard.Numeric,
            initialValue: table?.TableNumber.ToString() ?? "");

        if (numberText == null)
        {
            return;
        }

        if (!int.TryParse(numberText, out int number) ||
            number < 1 || number > 200)
        {
            await DisplayAlertAsync(
                "Validare",
                "Numărul mesei trebuie să fie între 1 și 200.",
                "OK");

            return;
        }

        if (_tables.Any(t =>
            t.TableNumber == number &&
            t.ID != table?.ID))
        {
            await DisplayAlertAsync(
                "Validare",
                "Există deja o masă cu acest număr.",
                "OK");

            return;
        }

        string? capacityText = await DisplayPromptAsync(
            title,
            "Introduceți numărul de locuri:",
            accept: "Salvează",
            cancel: "Anulează",
            keyboard: Keyboard.Numeric,
            initialValue: table?.Capacity.ToString() ?? "");

        if (capacityText == null)
        {
            return;
        }

        if (!int.TryParse(capacityText, out int capacity) ||
            capacity < 1 || capacity > 30)
        {
            await DisplayAlertAsync(
                "Validare",
                "Capacitatea trebuie să fie între 1 și 30 de persoane.",
                "OK");

            return;
        }

        if (table != null && capacity < table.OccupiedSeats)
        {
            await DisplayAlertAsync(
                "Validare",
                $"Masa are deja {table.OccupiedSeats} invitați repartizați.",
                "OK");

            return;
        }

        var newTable = new WeddingTable
        {
            ID = table?.ID ?? 0,
            TableNumber = number,
            Capacity = capacity,
            WeddingID = wedding.ID
        };

        try
        {
            SetLoading(true);

            if (table == null)
            {
                await _tableService.AddTableAsync(newTable);
            }
            else
            {
                await _tableService.UpdateTableAsync(newTable);
            }

            await LoadTablesAsync(wedding.ID);

            await DisplayAlertAsync(
                "Succes",
                table == null
                    ? "Masa a fost adăugată cu succes."
                    : "Masa a fost modificată cu succes.",
                "OK");
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private async void OnDeleteClicked(
        object? sender, EventArgs e)
    {
        if (_isLoading)
        {
            return;
        }

        if (sender is not Button button ||
            button.BindingContext is not WeddingTable table ||
            WeddingPicker.SelectedItem is not Wedding wedding)
        {
            return;
        }

        if (table.OccupiedSeats > 0)
        {
            await DisplayAlertAsync(
                "Ștergere imposibilă",
                "Masa are invitați repartizați și nu poate fi ștearsă.",
                "OK");

            return;
        }

        bool confirm = await DisplayAlertAsync(
            "Confirmare ștergere",
            $"Sigur dorești să ștergi masa {table.TableNumber}?",
            "Șterge",
            "Anulează");

        if (!confirm)
        {
            return;
        }

        try
        {
            SetLoading(true);

            await _tableService.DeleteTableAsync(table.ID);

            await LoadTablesAsync(wedding.ID);

            await DisplayAlertAsync(
                "Succes",
                "Masa a fost ștearsă cu succes.",
                "OK");
        }
        catch (Exception ex)
        {
            await ShowErrorAsync(ex);
        }
        finally
        {
            SetLoading(false);
        }
    }

    private void SetLoading(bool value)
    {
        _isLoading = value;

        LoadingIndicator.IsRunning = value;
        LoadingIndicator.IsVisible = value;

        WeddingPicker.IsEnabled = !value;

        AddButton.IsEnabled =
            !value && WeddingPicker.SelectedItem is Wedding;

        TablesCollection.IsEnabled = !value;
    }

    private void ShowMessage(string message)
    {
        MessageLabel.Text = message;
        MessageLabel.IsVisible = true;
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
                "Verificați numărul și capacitatea mesei.",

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
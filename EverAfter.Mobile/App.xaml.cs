using EverAfter.Mobile.Services;
using EverAfter.Mobile.Views;

namespace EverAfter.Mobile;

public partial class App : Application
{
    private readonly AuthService _authService;

    public App(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        return new Window(new LoginPage(_authService));
    }
}
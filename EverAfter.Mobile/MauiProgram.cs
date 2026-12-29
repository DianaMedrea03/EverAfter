using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using EverAfter.Mobile.Services;

namespace EverAfter.Mobile;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        var handler = new HttpClientHandler();

#if DEBUG && ANDROID
        handler.ServerCertificateCustomValidationCallback =
            (message, cert, chain, errors) =>
            {
                if (cert == null || message.RequestUri == null)
                {
                    return false;
                }

                if (message.RequestUri.Host != "10.0.2.2" ||
                    message.RequestUri.Port != 7047)
                {
                    return false;
                }

                if (DateTime.Now < cert.NotBefore ||
                    DateTime.Now > cert.NotAfter)
                {
                    return false;
                }

                var fingerprint = cert.GetCertHashString(
                    HashAlgorithmName.SHA256);

                return string.Equals(
                    fingerprint,
                    "FA6ECC423EBE2C1FB9BB849FD71B9D0884FE8008EC147178C842B41CFD10B7D7",
                    StringComparison.OrdinalIgnoreCase);
            };
#endif

        var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri(
                DeviceInfo.Platform == DevicePlatform.Android
                    ? "https://10.0.2.2:7047/"
                    : "https://localhost:7047/"),

            Timeout = TimeSpan.FromSeconds(30)
        };

        builder.Services.AddSingleton<HttpClient>(httpClient);
        builder.Services.AddSingleton<AuthService>();
        builder.Services.AddSingleton<WeddingService>();
        builder.Services.AddSingleton<LocationService>();
        builder.Services.AddSingleton<GuestService>();
        builder.Services.AddSingleton<WeddingTableService>();
#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
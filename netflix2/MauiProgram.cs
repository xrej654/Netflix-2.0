using Microsoft.Extensions.Logging;
using netflix2.Data;
using CommunityToolkit.Maui;

namespace netflix2
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

            builder.Services.AddSingleton<Database>(s =>
            {
#if WINDOWS
                string dbPath = "netflix.db3";
#elif ANDROID
                string dbPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "netflix.db3"
                );
#endif

                return new Database( dbPath );
            });

            builder.Services.AddSingleton<UserSession>(s => new UserSession());

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<CreateAccountPage>();
            builder.Services.AddTransient<PasswordResetPage>();
            builder.Services.AddTransient<MenuPage>();
            builder.Services.AddTransient<PremirePage>();
            builder.Services.AddTransient<DownloadPage>();
            builder.Services.AddTransient<AccountPage>();
            builder.Services.AddTransient<FilterPopup>();
            builder.Services.AddTransient<AddMoviePopup>();

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}

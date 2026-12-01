using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;
using ReceitasDaVovo.Services;
using ReceitasDaVovo.ViewModels;
using ReceitasDaVovo.Views;

namespace ReceitasDaVovo;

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

        // Remove o sublinhado padrão do Android nos campos de texto
        EntryHandler.Mapper.AppendToMapping("SemSublinhado", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });
        EditorHandler.Mapper.AppendToMapping("SemSublinhado", (handler, view) =>
        {
#if ANDROID
            handler.PlatformView.BackgroundTintList =
                Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
#endif
        });

        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<AuthService>();

        // Login / cadastro
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();

        builder.Services.AddTransient<ReceitasViewModel>();
        builder.Services.AddTransient<MainPage>();

        builder.Services.AddTransient<NovaReceitaViewModel>();
        builder.Services.AddTransient<NovaReceitaPage>();

        builder.Services.AddTransient<DetalheReceitaViewModel>();
        builder.Services.AddTransient<DetalheReceitaPage>();

        builder.Services.AddTransient<ListaComprasViewModel>();
        builder.Services.AddTransient<ListaComprasPage>();

        builder.Services.AddTransient<FavoritasViewModel>();
        builder.Services.AddTransient<FavoritasPage>();

        builder.Services.AddTransient<PerfilViewModel>();
        builder.Services.AddTransient<PerfilPage>();

        builder.Services.AddTransient<AdminViewModel>();
        builder.Services.AddTransient<AdminPage>();

        builder.Services.AddTransient<CategoriasViewModel>();
        builder.Services.AddTransient<CategoriasPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}

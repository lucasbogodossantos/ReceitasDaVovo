using ReceitasDaVovo.Views;

namespace ReceitasDaVovo;

public partial class AppShell : Shell
{
    private static bool _rotasRegistradas;

    public AppShell()
    {
        InitializeComponent();

        // O AppShell é recriado a cada login; as rotas só podem ser registradas uma vez.
        if (!_rotasRegistradas)
        {
            Routing.RegisterRoute(nameof(NovaReceitaPage), typeof(NovaReceitaPage));
            Routing.RegisterRoute(nameof(DetalheReceitaPage), typeof(DetalheReceitaPage));
            Routing.RegisterRoute(nameof(CategoriasPage), typeof(CategoriasPage));
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            _rotasRegistradas = true;
        }
    }

    private async void OnGerenciarCategoriasClicked(object? sender, EventArgs e)
    {
        FlyoutIsPresented = false;
        await GoToAsync(nameof(CategoriasPage));
    }
}

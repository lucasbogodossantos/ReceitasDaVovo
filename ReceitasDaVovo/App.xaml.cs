using Microsoft.Extensions.DependencyInjection;
using ReceitasDaVovo.Services;
using ReceitasDaVovo.Views;

namespace ReceitasDaVovo;

public partial class App : Application
{
    private readonly AuthService _auth;
    private readonly IServiceProvider _services;

    public App(AuthService auth, IServiceProvider services)
    {
        InitializeComponent();
        _auth = auth;
        _services = services;
    }

    // Sem sessão -> tela de login/cadastro; com sessão -> app
    protected override Window CreateWindow(IActivationState? activationState)
    {
        Page pagina = _auth.EstaLogado
            ? new AppShell()
            : _services.GetRequiredService<LoginPage>();

        return new Window(pagina);
    }
}

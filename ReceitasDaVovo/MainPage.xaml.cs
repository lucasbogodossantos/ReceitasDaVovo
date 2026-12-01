using ReceitasDaVovo.Models;
using ReceitasDaVovo.ViewModels;

namespace ReceitasDaVovo;

public partial class MainPage : ContentPage
{
    private readonly ReceitasViewModel _viewModel;

    public MainPage(ReceitasViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CarregarCommand.ExecuteAsync(null);
    }

    private void OnFiltroClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: OpcaoCategoria filtro })
            _viewModel.FiltrarCommand.Execute(filtro.Nome);
    }

    private async void OnReceitaTapped(object? sender, TappedEventArgs e)
    {
        if (e.Parameter is Receita receita)
            await _viewModel.AbrirReceitaCommand.ExecuteAsync(receita);
    }

    private async void OnFavoritaCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox { BindingContext: Receita receita })
        {
            receita.Favorita = e.Value;
            await _viewModel.SalvarFavoritaCommand.ExecuteAsync(receita);
        }
    }
}

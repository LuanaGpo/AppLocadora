namespace AppLocadora.Views;

public partial class PgCliente : ContentPage
{
    public PgCliente()
    {
        InitializeComponent();
    }
    private async void OnHistoricoClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PgHistorico());
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (Models.Sessao.Instancia.UsuarioLogado != null)
        {
            lblBoasVindas.Text = $"Olá, {Models.Sessao.Instancia.UsuarioLogado.Nome}!";
        }
    }
}
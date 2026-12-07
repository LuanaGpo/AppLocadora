namespace AppLocadora.Views;

public partial class PgAdmin : ContentPage
{
    public PgAdmin()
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
            lblBoasVindas.Text = $"Olá, Admin {Models.Sessao.Instancia.UsuarioLogado.Nome}!";
        }


    }
}

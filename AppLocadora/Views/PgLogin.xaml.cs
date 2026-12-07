namespace AppLocadora.Views;

public partial class PgLogin : ContentPage
{
	public PgLogin()
	{
		InitializeComponent();
	}

    private async void OnRegistroClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new PgRegistro());
    }
}
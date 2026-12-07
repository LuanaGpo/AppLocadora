namespace AppLocadora.Views;

public partial class PgSplash : ContentPage
{
    public PgSplash()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await Task.WhenAll(
            imgLogo.FadeTo(1, 1500, Easing.CubicOut),
            imgLogo.ScaleTo(1.2, 1500, Easing.CubicOut),
            lblTitulo.FadeTo(1, 2000, Easing.CubicIn)
        );

        await Task.Delay(500);
        Application.Current.MainPage = new NavigationPage(new PgLogin());
    }
}
namespace AppLocadora.Views;

public partial class PgHistorico : ContentPage
{
    public PgHistorico()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ViewModels.ItemViewModel vm)
        {
            vm.CarregarHistorico();
        }
    }
}
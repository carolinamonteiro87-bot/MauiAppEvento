namespace MauiAppEvento;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void BtnSobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SobrePage());
    }

    private async void BtnReserva_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ReservaPage());
    }
}
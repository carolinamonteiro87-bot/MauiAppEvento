namespace MauiAppEvento;

public partial class ResumoPage : ContentPage
{
    private Evento evento;

    public ResumoPage(Evento eventoRecebido)
    {
        InitializeComponent();

        evento = eventoRecebido;
        BindingContext = evento;

        LabelEvento.Text = $"Nome do evento: {evento.NomeEvento}";
        LabelInicio.Text = $"Data de início: {evento.DataInicio:dd/MM/yyyy}";
        LabelTermino.Text = $"Data de término: {evento.DataTermino:dd/MM/yyyy}";
        LabelDias.Text = $"Duração do evento: {evento.Dias} dias";
        LabelParticipantes.Text = $"Número de participantes: {evento.NumeroParticipantes}";
        LabelLocal.Text = $"Local do evento: {evento.LocalEvento}";
        LabelCategoria.Text = $"Categoria: {evento.Categoria}";
        LabelPreco.Text = $"Custo por participante: R$ {evento.CustoPorParticipante:F2}";
        LabelTotal.Text = $"Custo total do evento: R$ {evento.CustoTotal:F2}";
    }

    private async void BtnConfirmar_Clicked(object sender, EventArgs e)
    {
        await DisplayAlertAsync("Confirmado", "Evento cadastrado com sucesso!", "OK");
        await Navigation.PopToRootAsync();
    }
}
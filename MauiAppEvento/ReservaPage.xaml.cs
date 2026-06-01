namespace MauiAppEvento;

public partial class ReservaPage : ContentPage
{
    private decimal preco = 0;

    public ReservaPage()
    {
        InitializeComponent();
    }

    private void PickerCategoria_SelectedIndexChanged(object sender, EventArgs e)
    {
        string categoria = PickerCategoria.SelectedItem?.ToString();

        if (categoria == "Gold")
            preco = 250;
        else if (categoria == "Platinum")
            preco = 450;
        else if (categoria == "Premium")
            preco = 650;

        LabelPreco.Text = $"Custo por participante: R$ {preco:F2}";
    }

    private async void BtnResumo_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EntryEvento.Text) ||
            string.IsNullOrWhiteSpace(EntryParticipantes.Text) ||
            string.IsNullOrWhiteSpace(EntryLocal.Text) ||
            PickerCategoria.SelectedItem == null)
        {
            await DisplayAlertAsync("Atenção", "Preencha todos os campos.", "OK");
            return;
        }

        if (!int.TryParse(EntryParticipantes.Text, out int participantes))
        {
            await DisplayAlertAsync("Atenção", "Digite um número válido de participantes.", "OK");
            return;
        }

        Evento evento = new Evento
        {
            NomeEvento = EntryEvento.Text,
            DataInicio = DateInicio.Date.Value,
            DataTermino = DateTermino.Date.Value,
            NumeroParticipantes = participantes,
            LocalEvento = EntryLocal.Text,
            Categoria = PickerCategoria.SelectedItem.ToString(),
            CustoPorParticipante = preco
        };

        if (evento.Dias <= 0)
        {
            await DisplayAlertAsync("Atenção", "A data de término deve ser depois da data de início.", "OK");
            return;
        }

        await Navigation.PushAsync(new ResumoPage(evento));
    }
}
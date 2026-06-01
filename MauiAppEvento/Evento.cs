namespace MauiAppEvento;

public class Evento
{
    public string NomeEvento { get; set; } = "";
    public DateTime DataInicio { get; set; }
    public DateTime DataTermino { get; set; }
    public int NumeroParticipantes { get; set; }
    public string LocalEvento { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal CustoPorParticipante { get; set; }

    public TimeSpan Duracao => DataTermino - DataInicio;

    public int Dias => Duracao.Days;

    public decimal CustoTotal => Dias * NumeroParticipantes * CustoPorParticipante;
}
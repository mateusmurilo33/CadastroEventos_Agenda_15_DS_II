namespace CadastroEventos.Models;

public class Evento
{
    public string NomeEvento { get; set; }

    public DateTime DataInicio { get; set; }

    public DateTime DataFim { get; set; }

    public int NumeroParticipantes { get; set; }

    public string LocalEvento { get; set; }

    public double CustoParticipante { get; set; }

    // Calcula a duração do evento
    public TimeSpan Duracao
    {
        get
        {
            return DataFim - DataInicio;
        }
    }

    // Calcula o custo total
    public double CustoTotal
    {
        get
        {
            return NumeroParticipantes * CustoParticipante;
        }
    }
}
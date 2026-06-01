using CadastroEventos.Models;

namespace CadastroEventos.Views;

public partial class ResumoEvento : ContentPage
{
    public ResumoEvento(Evento evento)
    {
        InitializeComponent();

        lblResumo.Text =
            $"Nome: {evento.NomeEvento}\n\n" +

            $"Data Inicial: {evento.DataInicio:dd/MM/yyyy}\n\n" +

            $"Data Final: {evento.DataFim:dd/MM/yyyy}\n\n" +

            $"Duração: {evento.Duracao.Days} dias\n\n" +

            $"Participantes: {evento.NumeroParticipantes}\n\n" +

            $"Local: {evento.LocalEvento}\n\n" +

            $"Custo por participante: R$ {evento.CustoParticipante:F2}\n\n" +

            $"Custo Total: R$ {evento.CustoTotal:F2}";
    }
}
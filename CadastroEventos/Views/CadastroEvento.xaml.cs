using CadastroEventos.Models;
using CadastroEventos.Views;

namespace CadastroEventos.Views;

public partial class CadastroEvento : ContentPage
{
    Evento evento = new Evento();

    public CadastroEvento()
    {
        InitializeComponent();

        BindingContext = evento;
    }

    private async void CadastrarEvento(object sender, EventArgs e)
    {
        evento.NomeEvento = txtNome.Text;

        evento.DataInicio = dtInicio.Date ?? DateTime.Now;

        evento.DataFim = dtFim.Date ?? DateTime.Now;

        evento.NumeroParticipantes =
            Convert.ToInt32(txtParticipantes.Text);

        evento.LocalEvento = txtLocal.Text;

        evento.CustoParticipante =
            Convert.ToDouble(txtCusto.Text);

        await Navigation.PushAsync(
            new ResumoEvento(evento));
    }
}
namespace SalonAppointments.Application.ViewModels;

public sealed class OpcaoServicoViewModel
{
    public int Numero { get; }
    public string Nome { get; }
    public decimal Preco { get; }

    public OpcaoServicoViewModel(int numero, string nome, decimal preco)
    {
        Numero = numero;
        Nome = nome;
        Preco = preco;
    }
}
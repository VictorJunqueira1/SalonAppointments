using SalonAppointments.Domain.Abstractions;

namespace SalonAppointments.Domain.Entities;

public sealed class Agendamento
{
    public Cliente Cliente { get; private set; }
    public IServico Servico { get; private set; }
    public string Data { get; private set; }

    public Agendamento(Cliente cliente, IServico servico, string data)
    {
        Cliente = cliente;
        Servico = servico;
        Data = data;
    }

    public string ExibirResumo()
    {
        return
            $"Cliente: {Cliente.Nome}\n" +
            $"Serviço: {Servico.Nome}\n" +
            $"Data: {Data}\n" +
            $"Preço: {Servico.CalcularPreco():C}";
    }
}
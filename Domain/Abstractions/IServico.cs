namespace SalonAppointments.Domain.Abstractions;

public interface IServico
{
    string Nome { get; }

    decimal CalcularPreco();
}
using SalonAppointments.Domain.Abstractions;

namespace SalonAppointments.Domain.Services;

public sealed class Corte : IServico
{
    public string Nome => "Corte";

    public decimal CalcularPreco()
    {
        return 50m;
    }
}
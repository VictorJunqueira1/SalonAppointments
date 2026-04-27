using SalonAppointments.Domain.Abstractions;

namespace SalonAppointments.Domain.Services;

public sealed class Manicure : IServico
{
    public string Nome => "Manicure";

    public decimal CalcularPreco()
    {
        return 30m;
    }
}
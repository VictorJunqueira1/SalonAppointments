using SalonAppointments.Application.Contracts;
using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Infrastructure.Persistence.InMemory;

public sealed class AgendamentoRepositoryEmMemoria : IAgendamentoRepository
{
    private readonly List<Agendamento> _agendamentos = new();

    public void Adicionar(Agendamento agendamento)
    {
        _agendamentos.Add(agendamento);
    }

    public IReadOnlyList<Agendamento> Listar()
    {
        return _agendamentos;
    }
}
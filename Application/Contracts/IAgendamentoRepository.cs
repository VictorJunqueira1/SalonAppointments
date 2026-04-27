using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Application.Contracts;

public interface IAgendamentoRepository
{
    void Adicionar(Agendamento agendamento);

    IReadOnlyList<Agendamento> Listar();
}
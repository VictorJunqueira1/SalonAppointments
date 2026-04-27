using SalonAppointments.Application.Contracts;
using SalonAppointments.Domain.Abstractions;
using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Application.Services;

public sealed class AgendamentoService
{
    private readonly IAgendamentoRepository _agendamentoRepository;

    public AgendamentoService(IAgendamentoRepository agendamentoRepository)
    {
        _agendamentoRepository = agendamentoRepository;
    }

    public Agendamento Criar(Cliente cliente, IServico servico, string data)
    {
        Agendamento agendamento = new Agendamento(cliente, servico, data);

        _agendamentoRepository.Adicionar(agendamento);

        return agendamento;
    }

    public IReadOnlyList<Agendamento> Listar()
    {
        return _agendamentoRepository.Listar();
    }
}
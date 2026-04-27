using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Application.Contracts;

public interface IClienteRepository
{
    void Adicionar(Cliente cliente);

    Cliente? ObterPorId(int id);

    IReadOnlyList<Cliente> Listar();
}
using SalonAppointments.Application.Contracts;
using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Infrastructure.Persistence.InMemory;

public sealed class ClienteRepositoryEmMemoria : IClienteRepository
{
    private readonly List<Cliente> _clientes = new();

    public void Adicionar(Cliente cliente)
    {
        _clientes.Add(cliente);
    }

    public Cliente? ObterPorId(int id)
    {
        return _clientes.FirstOrDefault(cliente => cliente.Id == id);
    }

    public IReadOnlyList<Cliente> Listar()
    {
        return _clientes;
    }
}
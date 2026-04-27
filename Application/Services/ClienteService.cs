using SalonAppointments.Application.Contracts;
using SalonAppointments.Domain.Entities;

namespace SalonAppointments.Application.Services;

public sealed class ClienteService
{
    private readonly IClienteRepository _clienteRepository;
    private int _proximoId = 1;

    public ClienteService(IClienteRepository clienteRepository)
    {
        _clienteRepository = clienteRepository;
    }

    public Cliente Cadastrar(string nome, string telefone)
    {
        Cliente cliente = new Cliente(_proximoId, nome, telefone);

        _clienteRepository.Adicionar(cliente);

        _proximoId++;

        return cliente;
    }

    public Cliente? ObterPorId(int id)
    {
        return _clienteRepository.ObterPorId(id);
    }

    public IReadOnlyList<Cliente> Listar()
    {
        return _clienteRepository.Listar();
    }
}
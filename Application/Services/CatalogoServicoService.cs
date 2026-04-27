using SalonAppointments.Application.ViewModels;
using SalonAppointments.Domain.Abstractions;

namespace SalonAppointments.Application.Services;

public sealed class CatalogoServicoService
{
    private readonly IReadOnlyList<IServico> _servicos;

    public CatalogoServicoService(IReadOnlyList<IServico> servicos)
    {
        _servicos = servicos;
    }

    public IReadOnlyList<OpcaoServicoViewModel> ListarOpcoes()
    {
        return [.. _servicos
            .Select((servico, index) => new OpcaoServicoViewModel(
                index + 1,
                servico.Nome,
                servico.CalcularPreco()
            ))];
    }

    public IServico? ObterPorNumero(int numero)
    {
        int index = numero - 1;

        if (index < 0 || index >= _servicos.Count)
        {
            return null;
        }

        return _servicos[index];
    }
}
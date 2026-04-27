using SalonAppointments.Application.Contracts;
using SalonAppointments.Application.Services;
using SalonAppointments.Domain.Abstractions;
using SalonAppointments.Domain.Services;
using SalonAppointments.Infrastructure.Persistence.InMemory;
using SalonAppointments.Presentation.Console;
using System.Globalization;

CultureInfo.DefaultThreadCurrentCulture = new CultureInfo("pt-BR");
CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("pt-BR");

IClienteRepository clienteRepository = new ClienteRepositoryEmMemoria();
IAgendamentoRepository agendamentoRepository = new AgendamentoRepositoryEmMemoria();

ClienteService clienteService = new(clienteRepository);
AgendamentoService agendamentoService = new(agendamentoRepository);

CatalogoServicoService catalogoServicoService = new(
    new List<IServico>
    {
        new Corte(),
        new Manicure()
    }
);

MenuConsole menuConsole = new(
    clienteService,
    agendamentoService,
    catalogoServicoService
);

menuConsole.Executar();
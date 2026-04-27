using SalonAppointments.Application.Services;
using SalonAppointments.Application.ViewModels;
using SalonAppointments.Domain.Abstractions;
using SalonAppointments.Domain.Entities;
using SalonAppointments.Presentation.Constants;

namespace SalonAppointments.Presentation.Console;

public sealed class MenuConsole
{
    private readonly ClienteService _clienteService;
    private readonly AgendamentoService _agendamentoService;
    private readonly CatalogoServicoService _catalogoServicoService;

    public MenuConsole(
        ClienteService clienteService,
        AgendamentoService agendamentoService,
        CatalogoServicoService catalogoServicoService)
    {
        _clienteService = clienteService;
        _agendamentoService = agendamentoService;
        _catalogoServicoService = catalogoServicoService;
    }

    public void Executar()
    {
        string? opcao;

        do
        {
            ExibirMenu();

            opcao = System.Console.ReadLine();

            System.Console.Clear();

            switch (opcao)
            {
                case MenuOptions.CadastrarCliente:
                    CadastrarCliente();
                    break;

                case MenuOptions.CriarAgendamento:
                    CriarAgendamento();
                    break;

                case MenuOptions.ListarAgendamentos:
                    ListarAgendamentos();
                    break;

                case MenuOptions.Sair:
                    ConsoleOutput.ExibirMensagem("Sistema finalizado.");
                    break;

                default:
                    ConsoleOutput.ExibirMensagem("Opção inválida.");
                    break;
            }

            if (opcao != MenuOptions.Sair)
            {
                ConsoleOutput.AguardarContinuacao();
            }

        } while (opcao != MenuOptions.Sair);
    }

    private static void ExibirMenu()
    {
        ConsoleOutput.ExibirTitulo("Sistema de Agendamento de Salão");
        ConsoleOutput.ExibirMensagem("1 - Cadastrar Cliente");
        ConsoleOutput.ExibirMensagem("2 - Criar Agendamento");
        ConsoleOutput.ExibirMensagem("3 - Listar Agendamentos");
        ConsoleOutput.ExibirMensagem("0 - Sair");
        System.Console.Write("Escolha uma opção: ");
    }

    private void CadastrarCliente()
    {
        ConsoleOutput.ExibirTitulo("Cadastro de Cliente");

        string nome = ConsoleInput.LerTexto("Nome: ");
        string telefone = ConsoleInput.LerTexto("Telefone: ");

        Cliente cliente = _clienteService.Cadastrar(nome, telefone);

        ConsoleOutput.ExibirMensagem("");
        ConsoleOutput.ExibirMensagem("Cliente cadastrado com sucesso!");
        ConsoleOutput.ExibirMensagem(cliente.ExibirDados());
    }

    private void CriarAgendamento()
    {
        ConsoleOutput.ExibirTitulo("Criar Agendamento");

        IReadOnlyList<Cliente> clientes = _clienteService.Listar();

        if (!clientes.Any())
        {
            ConsoleOutput.ExibirMensagem("Nenhum cliente cadastrado.");
            return;
        }

        ConsoleOutput.ExibirMensagem("Clientes disponíveis:");

        foreach (Cliente cliente in clientes)
        {
            ConsoleOutput.ExibirMensagem($"{cliente.Id} - {cliente.Nome}");
        }

        int? clienteId = ConsoleInput.LerInteiro("Escolha o ID do cliente: ");

        if (clienteId is null)
        {
            ConsoleOutput.ExibirMensagem("ID inválido.");
            return;
        }

        Cliente? clienteSelecionado = _clienteService.ObterPorId(clienteId.Value);

        if (clienteSelecionado is null)
        {
            ConsoleOutput.ExibirMensagem("Cliente não encontrado.");
            return;
        }

        ConsoleOutput.ExibirMensagem("");
        ConsoleOutput.ExibirMensagem("Serviços disponíveis:");

        IReadOnlyList<OpcaoServicoViewModel> opcoesServicos = _catalogoServicoService.ListarOpcoes();

        foreach (OpcaoServicoViewModel opcaoServico in opcoesServicos)
        {
            ConsoleOutput.ExibirMensagem(
                $"{opcaoServico.Numero} - {opcaoServico.Nome} - {opcaoServico.Preco:C}"
            );
        }

        int? numeroServico = ConsoleInput.LerInteiro("Escolha o serviço: ");

        if (numeroServico is null)
        {
            ConsoleOutput.ExibirMensagem("Serviço inválido.");
            return;
        }

        IServico? servicoSelecionado = _catalogoServicoService.ObterPorNumero(numeroServico.Value);

        if (servicoSelecionado is null)
        {
            ConsoleOutput.ExibirMensagem("Serviço não encontrado.");
            return;
        }

        string data = ConsoleInput.LerTexto("Data do agendamento: ");

        Agendamento agendamento = _agendamentoService.Criar(
            clienteSelecionado,
            servicoSelecionado,
            data
        );

        ConsoleOutput.ExibirMensagem("");
        ConsoleOutput.ExibirMensagem("Agendamento criado com sucesso!");
        ConsoleOutput.ExibirMensagem("");
        ConsoleOutput.ExibirMensagem(agendamento.ExibirResumo());
    }

    private void ListarAgendamentos()
    {
        ConsoleOutput.ExibirTitulo("Agendamentos");

        IReadOnlyList<Agendamento> agendamentos = _agendamentoService.Listar();

        if (!agendamentos.Any())
        {
            ConsoleOutput.ExibirMensagem("Nenhum agendamento cadastrado.");
            return;
        }

        foreach (Agendamento agendamento in agendamentos)
        {
            ConsoleOutput.ExibirLinha();
            ConsoleOutput.ExibirMensagem(agendamento.ExibirResumo());
        }
    }
}
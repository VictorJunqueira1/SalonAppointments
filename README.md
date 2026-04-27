# SalonAppointments

Sistema simples de agendamento de salão desenvolvido em C# Console App, com organização em camadas internas no próprio projeto.

O objetivo do sistema é permitir o cadastro de clientes, a criação de agendamentos e a listagem dos agendamentos realizados.

---

## Objetivo

Criar um sistema de agendamento de salão com as seguintes funcionalidades:

- Cadastrar clientes;
- Cadastrar serviços fixos no sistema;
- Criar agendamentos;
- Listar agendamentos cadastrados.

O projeto foi desenvolvido com foco em simplicidade, organização e aplicação básica dos princípios SOLID e DRY, sem utilizar Class Libraries, banco de dados ou uma estrutura robusta de DDD.

---

## Tecnologias utilizadas

- C#
- .NET Console App
- Programação Orientada a Objetos
- Listas em memória
- Arquitetura em camadas dentro do próprio projeto

---

## Estrutura do projeto

```txt
SalonAppointments
│
├── Domain
│   ├── Abstractions
│   │   └── IServico.cs
│   │
│   ├── Entities
│   │   ├── Pessoa.cs
│   │   ├── Cliente.cs
│   │   └── Agendamento.cs
│   │
│   └── Services
│       ├── Corte.cs
│       └── Manicure.cs
│
├── Application
│   ├── Contracts
│   │   ├── IClienteRepository.cs
│   │   └── IAgendamentoRepository.cs
│   │
│   ├── Services
│   │   ├── ClienteService.cs
│   │   ├── AgendamentoService.cs
│   │   └── CatalogoServicoService.cs
│   │
│   └── ViewModels
│       └── OpcaoServicoViewModel.cs
│
├── Infrastructure
│   └── Persistence
│       └── InMemory
│           ├── ClienteRepositoryEmMemoria.cs
│           └── AgendamentoRepositoryEmMemoria.cs
│
├── Presentation
│   ├── Console
│   │   ├── MenuConsole.cs
│   │   ├── ConsoleInput.cs
│   │   └── ConsoleOutput.cs
│   │
│   └── Constants
│       └── MenuOptions.cs
│
├── Program.cs
└── SalonAppointments.csproj
```

---

## Responsabilidade das camadas

### Domain

A camada `Domain` contém as regras e modelos principais do sistema.

Ela representa os conceitos centrais da aplicação, como cliente, pessoa, serviço e agendamento.

Não possui dependência com console, banco de dados ou infraestrutura.

Principais arquivos:

- `Pessoa.cs`
- `Cliente.cs`
- `Agendamento.cs`
- `IServico.cs`
- `Corte.cs`
- `Manicure.cs`

---

### Application

A camada `Application` contém os serviços responsáveis por coordenar as ações do sistema.

Ela não exibe dados diretamente no console e não armazena informações diretamente em listas. Em vez disso, utiliza contratos de repositórios.

Principais arquivos:

- `ClienteService.cs`
- `AgendamentoService.cs`
- `CatalogoServicoService.cs`
- `IClienteRepository.cs`
- `IAgendamentoRepository.cs`
- `OpcaoServicoViewModel.cs`

---

### Infrastructure

A camada `Infrastructure` contém a implementação técnica de armazenamento dos dados.

Neste projeto, os dados são armazenados em memória utilizando listas.

Principais arquivos:

- `ClienteRepositoryEmMemoria.cs`
- `AgendamentoRepositoryEmMemoria.cs`

---

### Presentation

A camada `Presentation` é responsável pela interação com o usuário no console.

Ela controla o menu, leitura de dados e exibição das mensagens.

Principais arquivos:

- `MenuConsole.cs`
- `ConsoleInput.cs`
- `ConsoleOutput.cs`
- `MenuOptions.cs`

---

## Entidades principais

### Pessoa

Classe abstrata que representa uma pessoa no sistema.

Atributos:

- `Nome`
- `Telefone`

Método:

- `ExibirDados()`

---

### Cliente

Classe que herda de `Pessoa`.

Atributos:

- `Id`
- `Nome`
- `Telefone`

Responsabilidade:

- Representar um cliente cadastrado no salão.

---

### Serviço

Os serviços são representados pela interface `IServico`.

Métodos e propriedades:

- `Nome`
- `CalcularPreco()`

Serviços implementados:

- `Corte`
- `Manicure`

---

### Agendamento

Classe que representa o agendamento de um serviço para um cliente.

Atributos:

- `Cliente`
- `Servico`
- `Data`

Método:

- `ExibirResumo()`

---

## Serviços disponíveis

| Serviço   | Preço |
|----------|-------|
| Corte    | R$ 50,00 |
| Manicure | R$ 30,00 |

---

## Funcionalidades do sistema

### 1. Cadastrar Cliente

Permite cadastrar um cliente informando:

- Nome;
- Telefone.

O sistema gera o `Id` do cliente automaticamente em memória.

---

### 2. Criar Agendamento

Permite criar um agendamento selecionando:

- Cliente cadastrado;
- Serviço disponível;
- Data em texto livre.

Exemplo de data:

```txt
22/04 14h
```

---

### 3. Listar Agendamentos

Exibe todos os agendamentos cadastrados durante a execução do sistema.

Exemplo de saída:

```txt
Cliente: Maria
Serviço: Corte
Data: 22/04 14h
Preço: R$ 50,00
```

---

### 0. Sair

Finaliza a execução do sistema.

---

## Menu do sistema

```txt
=== Sistema de Agendamento de Salão ===
1 - Cadastrar Cliente
2 - Criar Agendamento
3 - Listar Agendamentos
0 - Sair
Escolha uma opção:
```

---

## Fluxo principal

1. O usuário inicia o sistema.
2. O menu principal é exibido.
3. O usuário cadastra um cliente.
4. O usuário cria um agendamento para esse cliente.
5. O usuário escolhe um serviço.
6. O usuário informa a data do agendamento.
7. O sistema salva o agendamento em memória.
8. O usuário pode listar os agendamentos cadastrados.

---

## Princípios aplicados

### SRP - Single Responsibility Principle

Cada classe possui uma responsabilidade clara.

Exemplos:

- `ClienteService` cuida das operações de cliente.
- `AgendamentoService` cuida dos agendamentos.
- `ConsoleInput` cuida da leitura de dados no console.
- `ConsoleOutput` cuida da exibição de mensagens no console.

---

### OCP - Open/Closed Principle

O sistema permite adicionar novos serviços sem alterar a lógica principal.

Para adicionar um novo serviço, basta criar uma nova classe implementando `IServico`.

Exemplo:

```csharp
public sealed class Escova : IServico
{
    public string Nome => "Escova";

    public decimal CalcularPreco()
    {
        return 40m;
    }
}
```

Depois, basta registrar o novo serviço no `Program.cs`.

---

### DIP - Dependency Inversion Principle

Os serviços da camada `Application` dependem de interfaces, e não diretamente das classes concretas.

Exemplo:

```csharp
private readonly IClienteRepository _clienteRepository;
```

Isso permite trocar a implementação do repositório futuramente sem alterar a regra principal do sistema.

---

### DRY - Don't Repeat Yourself

O projeto evita repetição de código separando responsabilidades reutilizáveis.

Exemplos:

- `ConsoleInput` centraliza leitura de dados.
- `ConsoleOutput` centraliza mensagens no console.
- `MenuOptions` centraliza as opções do menu.

---

## Armazenamento dos dados

O sistema utiliza armazenamento em memória.

Isso significa que os dados existem apenas enquanto o sistema está em execução.

Ao fechar o programa, os clientes e agendamentos cadastrados são perdidos.

Essa escolha foi feita para manter o projeto simples e adequado ao escopo da atividade.

---

## Como executar o projeto

Na raiz do projeto, execute:

```bash
dotnet run
```

Ou abra o projeto no Visual Studio e pressione:

```txt
F5
```

ou

```txt
Ctrl + F5
```

## Critérios de aceitação

O projeto estará correto quando:

- Permitir cadastrar clientes;
- Permitir criar agendamentos;
- Permitir listar agendamentos;
- Permitir escolher serviço por número;
- Exibir o preço do serviço;
- Usar `Pessoa` como classe abstrata;
- Usar `Cliente` herdando de `Pessoa`;
- Usar `IServico` como interface;
- Ter `Corte` e `Manicure` implementando `IServico`;
- Usar listas em memória;
- Manter responsabilidades separadas por camada.

---

## Possíveis melhorias futuras

Algumas melhorias possíveis para versões futuras:

- Adicionar validação de campos obrigatórios;
- Evitar conflito de horários;
- Persistir dados em arquivo JSON;
- Adicionar novos serviços;
- Criar edição e remoção de clientes;
- Criar edição e cancelamento de agendamentos;
- Adicionar testes automatizados;
- Migrar para banco de dados;
- Criar uma interface gráfica ou API.

---
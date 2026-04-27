namespace SalonAppointments.Domain.Entities;

public sealed class Cliente : Pessoa
{
    public int Id { get; private set; }

    public Cliente(int id, string nome, string telefone) : base(nome, telefone)
    {
        Id = id;
    }

    public override string ExibirDados()
    {
        return $"ID: {Id}\n{base.ExibirDados()}";
    }
}
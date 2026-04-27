namespace SalonAppointments.Domain.Entities;

public abstract class Pessoa
{
    public string Nome { get; private set; }
    public string Telefone { get; private set; }

    protected Pessoa(string nome, string telefone)
    {
        Nome = nome;
        Telefone = telefone;
    }

    public virtual string ExibirDados()
    {
        return $"Nome: {Nome}\nTelefone: {Telefone}";
    }
}
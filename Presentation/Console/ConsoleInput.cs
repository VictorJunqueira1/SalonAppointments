namespace SalonAppointments.Presentation.Console;

public static class ConsoleInput
{
    public static string LerTexto(string mensagem)
    {
        System.Console.Write(mensagem);

        return System.Console.ReadLine() ?? string.Empty;
    }

    public static int? LerInteiro(string mensagem)
    {
        System.Console.Write(mensagem);

        bool valorValido = int.TryParse(System.Console.ReadLine(), out int valor);

        if (!valorValido)
        {
            return null;
        }

        return valor;
    }
}
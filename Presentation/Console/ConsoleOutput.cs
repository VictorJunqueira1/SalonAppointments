namespace SalonAppointments.Presentation.Console;

public static class ConsoleOutput
{
    public static void ExibirTitulo(string titulo)
    {
        System.Console.WriteLine($"=== {titulo} ===");
    }

    public static void ExibirMensagem(string mensagem)
    {
        System.Console.WriteLine(mensagem);
    }

    public static void ExibirLinha()
    {
        System.Console.WriteLine("----------------------------");
    }

    public static void AguardarContinuacao()
    {
        System.Console.WriteLine();
        System.Console.WriteLine("Pressione qualquer tecla para continuar...");
        System.Console.ReadKey();
        System.Console.Clear();
    }
}
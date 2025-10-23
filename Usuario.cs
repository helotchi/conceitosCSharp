namespace ConceitosCSharp;
public class Usuario
{
    public string Nome { get; set; }
    public string Sobrenome { get; set; }

    public static string BoasVindas()
    {
        Console.WriteLine("Digite seu nome:");

        string nome = Console.ReadLine();

        if (nome is not null) Console.WriteLine($"Olá, {nome.Trim()}! Seja muito bem-vindo(a)!");

        return nome;
    }

    public static void ConcatenaSobrenome(string nome)
    {
        Console.WriteLine("Digite seu sobrenome:");

        string sobrenome = Console.ReadLine();

        if (sobrenome is not null) Console.WriteLine($"Nome completo {nome.Trim()} {sobrenome.Trim()}.");
    }
}

namespace ConceitosCSharp;
public static class Caracter
{
    public static void QuantidadeCaracteres()
    {
        Console.WriteLine("Digite uma ou mais palavras:");
        string palavras = Console.ReadLine();

        var count = 0;

        if (palavras is not null)
        {
            for (int i = 0; i < palavras.Length; i++)
            {
                char caracter = palavras[i];
                if (char.IsWhiteSpace(caracter))
                    continue;
                count++;
            }
            Console.WriteLine("As palavras tem " + count + " caracteres");
        }
    }
}

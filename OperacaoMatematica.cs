using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConceitosCSharp;
public static class OperacaoMatematica
{
    public static void ValoresOperacaoMatematica()
    {
        Console.WriteLine("Digite o primeiro valor:");
        string valor1Str = Console.ReadLine();
        double valor1 = Convert.ToDouble(valor1Str);

        Console.WriteLine("Digite o segundo valor:");
        string valor2Str = Console.ReadLine();
        double valor2 = Convert.ToDouble(valor2Str);

        if (valor1 != 0 && valor2 != 0)
        {
            Soma(valor1, valor2);
            Subtracao(valor1, valor2);
            Multiplicacao(valor1, valor2);
            Divisao(valor1, valor2);
            Media(valor1, valor2);
        }
        else
        {
            Console.WriteLine("Algum valor está zerado");
        }
    }

    private static void Soma(double valor1, double valor2) => Console.WriteLine(valor1 + valor2);

    private static void Subtracao(double valor1, double valor2) => Console.WriteLine(valor1 - valor2);

    private static void Multiplicacao(double valor1, double valor2) => Console.WriteLine(valor1 * valor2);

    private static void Divisao(double valor1, double valor2) => Console.WriteLine(valor1 / valor2);

    private static void Media(double valor1, double valor2) => Console.WriteLine((valor1 + valor2) / 2);
}

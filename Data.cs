using System.Globalization;

namespace ConceitosCSharp;
internal static class Data
{
    public static void ImprimirDatas()
    {
        DateTime dataAtual = DateTime.Now;

        Console.WriteLine(dataAtual.ToString("D", new CultureInfo("pt-BR")));
        Console.WriteLine(dataAtual.ToString("dd/MM/yyyy", new CultureInfo("pt-BR")));
        Console.WriteLine(dataAtual.ToString("H:mm:ss", new CultureInfo("pt-BR")));
        Console.WriteLine(dataAtual.ToString("dd MMMM yyyy", new CultureInfo("pt-BR")));
    }
}

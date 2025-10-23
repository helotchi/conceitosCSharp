namespace ConceitosCSharp;
public static class Veiculo
{
    public static void Placa()
    {
        Console.WriteLine("Digite a placa do carro:");
        string placa = Console.ReadLine();

        if (placa.Length == 7)
        {
            if (char.IsLetter(placa[0]) &&
                char.IsLetter(placa[1]) &&
                char.IsLetter(placa[2]) &&
                char.IsDigit(placa[3]) &&
                char.IsDigit(placa[4]) &&
                char.IsDigit(placa[5]) &&
                char.IsDigit(placa[6])
            ) Console.WriteLine("Verdadeiro");
            else Console.WriteLine("Falso");
        }
        else Console.WriteLine("Falso");
    }
}

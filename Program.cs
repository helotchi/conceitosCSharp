namespace ConceitosCSharp;
class Program()
{
    static void Main()
    {
        Usuario usuario = new Usuario();
        usuario.Nome = Usuario.BoasVindas();
        Usuario.ConcatenaSobrenome(usuario.Nome);

        OperacaoMatematica.ValoresOperacaoMatematica();

        Caracter.QuantidadeCaracteres();

        Veiculo.Placa();

        Data.ImprimirDatas();
    }
}

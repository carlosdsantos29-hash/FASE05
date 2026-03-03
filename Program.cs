using carlos;
using FASE04;
using static Cliente;

class Program
{
    static void Main(string[] args)
    {
        PessoaFisica cliente1 = new PessoaFisica
        {
            Nome = "Daniel",
            CPF = "123.456.789-00"
        };

        PessoaFisica cliente2 = new PessoaFisica
        {
            Nome = "Maria",
            CPF = "987.654.321-00"
        };

        ContaCorrente conta1 = new ContaCorrente
        {
            NumeroConta = "001",
            Titular = cliente1
        };

        ContaCorrente conta2 = new ContaCorrente
        {
            NumeroConta = "002",
            Titular = cliente2
        };

        conta1.Depositar(10000000000);

        TransacaoPix pix = new TransacaoPix
        {
            Valor = 2000,
            Origem = conta1,
            Destino = conta2,
            ChavePix = "email@email.com"
        };

        pix.Executar();
        decimal ValorDesconvertido = 1000000000;
        ConversorGrandeza conversor = new ConversorBilhoes();
        ExibirRelatorio(ValorDesconvertido, conversor);
        
        decimal ValorDesconvertido2 = 2000000000000;
        ConversorGrandeza conversor2 = new ConversorTrilhoes();
        ExibirRelatorio(ValorDesconvertido2, conversor2);


        conta1.ExibirSaldo();
        conta2.ExibirSaldo();

        Console.ReadLine();
    }
    public static void ExibirRelatorio(decimal valorBruto, ConversorGrandeza conversor)
    {
        decimal valorConvertido =  conversor.Converter(valorBruto);
        Console.WriteLine($"Valor Convertido: {valorConvertido:N2} {conversor.ObterSimbolo()}");
    }
}

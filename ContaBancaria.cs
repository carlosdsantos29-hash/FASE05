using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos
{
    public abstract class ContaBancaria
    {
        public string Agencia { get; set; }
        public Cliente Titular { get; set; }
        public string NumeroConta { get; set; }
        public decimal Saldo { get; set; }
        public abstract void CalcularTarifa();
        public void Depositar(decimal valor)
        {
            if (valor > 0)
                Saldo += valor;
        }

        public void ExibirSaldo()
        {
            Console.WriteLine($"Saldo: {Saldo:C}");
        }

    }
    public class ContaCorrente : ContaBancaria
    {
        public override void CalcularTarifa()
        {
            Saldo -= 15.00m;
        }
    }
}
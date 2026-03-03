using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos
{
    public abstract class Transacao
    {
        protected decimal _valor;

        public decimal Valor
        {
            get { return _valor; }
            set
            {
                if (value > 0)
                {
                    _valor = value;
                }
                else
                {
                    Console.WriteLine("Erro: O valor deve ser maior que zero.");
                }
            }
        }
        public string Tipo { get; set; }
        public DateTime Data { get; set; } = DateTime.Now;
        public ContaBancaria Origem { get; set; }
        public ContaBancaria Destino { get; set; }
        public virtual bool Validar()
        {
            return Valor > 0;
        }
        public void Executar()
        {
            if (Validar())
            {
                Origem.Saldo -= _valor;
                Destino.Depositar(_valor);
                Console.WriteLine("Transação realizada com sucesso!");
            }
            else
            {
                Console.WriteLine("Transação inválida!");
            }
        }


    }
    public class TransacaoPix : Transacao
    {
        public string ChavePix { get; set; }
        public override bool Validar()
        {
            return base.Validar() && _valor <= 10000;
        }
    }
    public class TransacaoTed : Transacao
    {
        public override bool Validar()
        {
            return base.Validar() && _valor > 5000;
        }
    }
}
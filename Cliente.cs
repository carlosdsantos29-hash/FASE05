using System;
using System.Collections.Generic;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public abstract class Cliente
{
    public string Nome { get; set; }
    public string Endereco { get; set; }
    public string Email { get; set; }

    public abstract void ExibirDocumento();
    public class PessoaFisica : Cliente
    {
        public string CPF { get; set; }

        public override void ExibirDocumento()
        {
            Console.WriteLine($"CPF: {CPF}");
        }
    }

    public class PessoaJuridica : Cliente
    {
        public string CNPJ { get; set; }
        public string RazaoSocial { get; set; }

        public override void ExibirDocumento()
        {
            Console.WriteLine($"CNPJ: {CNPJ}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace carlos
{
    public class Banco
    {
        private string _nome = string.Empty;

        public string Nome
        {
            get { return _nome.ToUpper(); }
            set
            {
                _nome = value ?? string.Empty;
            }
        }

        private string _codBacen = string.Empty;
        public string CodBacen
        {
            get { return _codBacen; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _codBacen = value;
                }
                else
                {
                    Console.WriteLine("Erro: Código BACEN não pode ser vazio.");
                }
            }
        }

    }
}
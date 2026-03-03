using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FASE04
{
    public class ConversorBilhoes : ConversorGrandeza
    {
        public decimal Converter(decimal valor) => valor / 1000000000m;
        public string ObterSimbolo() => "Bi";

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FASE04
{
    public interface ConversorGrandeza
    {
        decimal Converter(decimal valor);
        string ObterSimbolo();
    }
  
}

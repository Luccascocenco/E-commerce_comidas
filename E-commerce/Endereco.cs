using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja
{
    internal class Endereco
    {
        public string Cidade;
        public string Estado;
        public decimal Frete = 0m;

        public decimal CalcularFrete()
        {
            if (Cidade == "Votorantim")
            {
                Frete = 10;
            }
            else if (Estado == "São Paulo")
            {
                Frete = 30;
            }
            else
            {
                Frete = 50;
            }
            return Frete;
        }
    }
}

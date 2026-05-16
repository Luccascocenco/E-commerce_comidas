using System;

namespace Loja
{
    internal class Cliente
    {
        public string Email;
        public Endereco Endereco;
        public string Senha;
        public string NivelConta;

        public decimal Desconto;
        public bool FreteGratis;

        public Cliente()
        {

        }

        public void CalcularBeneficios()
        {
            if (NivelConta == "Bronze")
            {
                Desconto = 10;
                FreteGratis = false;
            }
            else if (NivelConta == "Prata")
            {
                Desconto = 20;
                FreteGratis = false;
            }
            else if (NivelConta == "Ouro")
            {
                Desconto = 30;
                FreteGratis = true;
            }
        }
    }
}
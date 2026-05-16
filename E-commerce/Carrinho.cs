using System;
using System.Collections.Generic;

namespace Loja
{
    internal class Carrinho
    {
        List<Produto> compra = new List<Produto>();
        Estante estante;

        public string MetodoPagamento;
        public string CondicaoPagamento;
        public int Parcelas;
        public List<DateTime> Vencimentos = new List<DateTime>();

        public Carrinho(Estante estante)
        {
            this.estante = estante;
        }

        public void Adicionar()
        {
            int n = 0;

            while (n != -1)
            {
                Console.WriteLine("\nProdutos disponíveis:");

                for (int i = 0; i < estante.Produtos.Count; i++)
                {
                    Produto p = estante.Produtos[i];
                    Console.WriteLine(i + " - " + p.Nome + " | " + p.Categoria + " | R$" + p.Preco);
                }

                Console.WriteLine("Digite o número do produto (-1 para finalizar):");
                n = int.Parse(Console.ReadLine());

                if (n >= 0 && n < estante.Produtos.Count)
                {
                    Produto produto = estante.Produtos[n];
                    compra.Add(produto);
                    Console.WriteLine(produto.Nome + " adicionado ao carrinho!");
                }
            }
        }

        public void EscolherPagamento(decimal totalFinal)
        {
            Console.WriteLine("\nMétodo de pagamento:");
            Console.WriteLine("1 - Cartão de Crédito");
            Console.WriteLine("2 - Cartão de Débito");
            Console.WriteLine("3 - Boleto");
            Console.WriteLine("4 - Pix");

            int opcao = int.Parse(Console.ReadLine());

            switch (opcao)
            {
                case 1:
                    MetodoPagamento = "Cartão de Crédito";
                    break;
                case 2:
                    MetodoPagamento = "Cartão de Débito";
                    break;
                case 3:
                    MetodoPagamento = "Boleto";
                    break;
                case 4:
                    MetodoPagamento = "Pix";
                    break;
            }

            if (MetodoPagamento == "Cartão de Crédito" || MetodoPagamento == "Boleto")
            {
                Console.WriteLine("Condição de pagamento:");
                Console.WriteLine("1 - À vista");
                Console.WriteLine("2 - Parcelado");

                int condicao = int.Parse(Console.ReadLine());

                if (condicao == 1)
                {
                    CondicaoPagamento = "À vista";
                    Parcelas = 1;
                }
                else
                {
                    CondicaoPagamento = "Parcelado";

                    Console.WriteLine("Digite número de parcelas (2 a 6):");
                    Parcelas = int.Parse(Console.ReadLine());

                    if (Parcelas < 2 || Parcelas > 6)
                    {
                        Parcelas = 2;
                    }

                    decimal valorParcela = totalFinal / Parcelas;

                    for (int i = 1; i <= Parcelas; i++)
                    {
                        DateTime vencimento = DateTime.Now.AddMonths(i);
                        Vencimentos.Add(vencimento);
                    }

                    Console.WriteLine("\nParcelas:");
                    for (int i = 0; i < Vencimentos.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}ª parcela: R${valorParcela:F2} - Vencimento: {Vencimentos[i]:dd/MM/yyyy}");
                    }
                }
            }
            else
            {
                CondicaoPagamento = "À vista";
                Parcelas = 1;
            }
        }

        public void MostrarCarrinho()
        {
            Console.WriteLine("\nItens no carrinho:");

            foreach (Produto p in compra)
            {
                Console.WriteLine(p.Nome + " | " + p.Categoria + " | R$" + p.Preco);
            }
        }

        public decimal TotalFinal(Cliente cliente)
        {
            decimal total = 0;

            foreach (Produto produto in compra)
            {
                total += produto.Preco;
            }

            decimal desconto = total * (cliente.Desconto / 100);

            decimal frete = 0;

            if (!cliente.FreteGratis)
            {
                frete = cliente.Endereco.CalcularFrete();
            }

            decimal totalFinal = total - desconto + frete;

            Console.WriteLine("\nCliente nivel: " + cliente.NivelConta);
            Console.WriteLine("Total produtos: " + total);
            Console.WriteLine("Desconto: " + desconto);
            Console.WriteLine("Frete: " + frete);
            Console.WriteLine("Total final: " + totalFinal);

            EscolherPagamento(totalFinal);

            Console.WriteLine("Método de pagamento: " + MetodoPagamento);
            Console.WriteLine("Condição: " + CondicaoPagamento);
            Console.WriteLine("----------------------------------------------------------------------");

            return totalFinal;
        }
    }
}
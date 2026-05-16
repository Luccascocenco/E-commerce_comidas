using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Loja
{
    internal class Estante
    {
        public List <Produto> Produtos = new List <Produto> ();
        public Estante() 
        {
            Produtos.Add(new Produto {Nome = "Sushi", Categoria = "Refeição", Preco = 35m });
            Produtos.Add(new Produto { Nome = "Parmegiana", Categoria = "Refeição", Preco = 30m });
            Produtos.Add(new Produto { Nome = "Strogonoff", Categoria = "Refeição", Preco = 20m });
            Produtos.Add(new Produto { Nome = "Churrasco", Categoria = "Refeição", Preco = 35m });
            Produtos.Add(new Produto { Nome = "Frango", Categoria = "Refeição", Preco = 20m });
            Produtos.Add(new Produto { Nome = "Feijoada", Categoria = "Refeição", Preco = 25m });
            Produtos.Add(new Produto { Nome = "Yakisoba", Categoria = "Refeição", Preco = 28m });
            Produtos.Add(new Produto { Nome = "Salada", Categoria = "Refeição", Preco = 18m });
            Produtos.Add(new Produto { Nome = "Sorvete", Categoria = "Sobremesa", Preco = 10m });
            Produtos.Add(new Produto { Nome = "Fondue", Categoria = "Sobremesa", Preco = 18m });
        }
    }
}

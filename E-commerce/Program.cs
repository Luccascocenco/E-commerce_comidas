using Loja;

Estante estante = new Estante();
Carrinho carrinho = new Carrinho(estante);

Cliente cliente1 = new Cliente();
Endereco endereco1 = new Endereco();
endereco1.Cidade = "Votorantim";
endereco1.Estado = "São Paulo";

cliente1.NivelConta = "Ouro";
cliente1.Endereco = endereco1;
cliente1.CalcularBeneficios();

Cliente cliente2 = new Cliente();
Endereco endereco2 = new Endereco();
endereco2.Cidade = "Sorocaba";
endereco2.Estado = "São Paulo";

cliente2.NivelConta = "Prata";
cliente2.Endereco = endereco2;
cliente2.CalcularBeneficios();

Cliente cliente3 = new Cliente();
Endereco endereco3 = new Endereco();
endereco3.Cidade = "Rio de Janeiro";
endereco3.Estado = "Rio de Janeiro";

cliente3.NivelConta = "Bronze";
cliente3.Endereco = endereco3;
cliente3.CalcularBeneficios();

carrinho.Adicionar();
carrinho.MostrarCarrinho();

Console.WriteLine("\nEscolha o cliente para finalizar:");
Console.WriteLine("1 - Ouro");
Console.WriteLine("2 - Prata");
Console.WriteLine("3 - Bronze");

int escolha = int.Parse(Console.ReadLine());

switch (escolha)
{
    case 1:
        carrinho.TotalFinal(cliente1);
        break;

    case 2:
        carrinho.TotalFinal(cliente2);
        break;

    case 3:
        carrinho.TotalFinal(cliente3);
        break;

    default:
        Console.WriteLine("Opção inválida.");
        break;
}
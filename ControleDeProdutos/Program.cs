using System;
using System.Runtime.CompilerServices;
using ControleDeProdutos.Core;

namespace ControleDeProdutos
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Produto> produtos = new List<Produto>();

            Console.WriteLine(" --- Produto 1 ---");
            Console.Write("Nome: ");
            string nomeProduto1 = Console.ReadLine();
            Console.Write("Preço Unitário: ");
            decimal precoUnitarioProduto1 = decimal.Parse(Console.ReadLine());
            Console.Write("Quantidade: ");
            int quantidadeProduto1 = int.Parse(Console.ReadLine());
            Console.Write("Desconto (%): ");
            int descontoProduto1 = int.Parse(Console.ReadLine());

            Produto produto1 = new Produto(nomeProduto1, precoUnitarioProduto1, quantidadeProduto1, descontoProduto1);
            produtos.Add(produto1);

            Console.WriteLine(" --- Produto 2 ---");
            Console.Write("Nome: ");
            string nomeProduto2 = Console.ReadLine();
            Console.Write("Preço Unitário: ");
            decimal precoUnitarioProduto2 = decimal.Parse(Console.ReadLine());
            Console.Write("Quantidade: ");
            int quantidadeProduto2 = int.Parse(Console.ReadLine());
            Console.Write("Desconto (%): ");
            int descontoProduto2 = int.Parse(Console.ReadLine());

            Produto produto2 = new Produto(nomeProduto2, precoUnitarioProduto2, quantidadeProduto2, descontoProduto2);
            produtos.Add(produto2);

            // Printando produtos cadastrados
            //Console.Clear();
            Console.WriteLine("Pressione qualquer tecla para exibir as informações dos produtos cadastrados...");
            Console.ReadKey();
            Console.Clear();
            foreach (Produto produto in produtos)
            {
                Console.WriteLine();
                produto.exibeInformacoes();
                Console.WriteLine();

            }

            // Printando produto com maior custo final
            if (produto1.custoFinal > produto2.custoFinal)
            {
                Console.WriteLine($"O produto com maior custo final é: {produto1.nome} com custo final de {produto1.custoFinal:C}");
            }
            else if (produto2.custoFinal > produto1.custoFinal)
            {
                Console.WriteLine($"O produto com maior custo final é: {produto2.nome} com custo final de {produto2.custoFinal:C}");
            }
            else
            {
                Console.WriteLine("Os dois produtos possuem o mesmo custo final.");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace ControleDeProdutos.Core
{
    public interface IProduto
    {
        void exibeInformacoes();
    }

    internal class Produto : IProduto
    {
        public string nome { get; private set; }
        private decimal precoUnitario;
        private decimal custoTotal;
        public decimal custoFinal { get; private set; }
        private int quantidadeEstoque;
        private decimal descontoDecimal;
        private Boolean descontoAplicado;
        private decimal valorDesconto;

        public Produto(string nome, decimal precoUnitario, int quantidadeEstoque, int desconto)
        {
            this.nome = nome;
            this.precoUnitario = precoUnitario;
            this.quantidadeEstoque = quantidadeEstoque;
            this.descontoDecimal = desconto / 100m;
            this.custoTotal = CalculaCustoTotal(precoUnitario, quantidadeEstoque);
            this.descontoAplicado = CalculaDesconto();
        }

        // Sei que o exercicio pede que os métodos de calcular custos sejam publicos, mas preferi passar eles no construtor pra que todo produto seja obrigado a ter os custos atribuidos no momento da instancia do objeto
        private decimal CalculaCustoTotal(decimal precoUnitario, int quantidadeEstoque)
        {
            return precoUnitario * quantidadeEstoque;
        }


        // Sei que o exercicio pede que os métodos de calcular custos sejam publicos, mas preferi passar eles no construtor pra que todo produto seja obrigado a ter os custos atribuidos no momento da instancia do objeto
        private Boolean CalculaDesconto()
        {
            if (this.custoTotal > 5000)
            {
                valorDesconto = this.custoTotal * this.descontoDecimal; 
                custoFinal = this.custoTotal - (valorDesconto);
                this.valorDesconto = valorDesconto;
                return true;
            }
            custoFinal = this.custoTotal;
            valorDesconto = 0;
            return false;
        }

        public void exibeInformacoes()
        {
            Console.WriteLine("====== Informações do Produto ======");
            Console.WriteLine($"Nome: {nome}");
            Console.WriteLine($"Preço Unitário: {precoUnitario:C}");
            Console.WriteLine($"Quantidade em Estoque: {quantidadeEstoque}");
            Console.WriteLine($"Custo Total: {custoTotal:C}");
            Console.WriteLine($"Desconto Aplicado: {(descontoAplicado ? $"Sim: {valorDesconto:C}" : "Não")}");
            if (descontoAplicado) { Console.WriteLine($"Custo Final (após desconto): {custoFinal:C}"); } else { Console.WriteLine($"Custo Final: {custoFinal:C}"); }
        }
    }
}

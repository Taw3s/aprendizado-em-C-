using System.Globalization;

namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 02 — Validação Blindada (while + TryParse + pt-BR)
 *
 * O QUE FAZER:
 * Crie um cadastro que NÃO fecha se o usuário errar — ele insiste com while até acertar!
 * 1. Peça o nome de um produto (não pode ser vazio nem só espaços -> string.IsNullOrWhiteSpace).
 * 2. Peça o preço (decimal > 0) usando:
 *    decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint, new CultureInfo("pt-BR"), out decimal preco)
 *    Teste digitar "10.50" (deve RECUSAR!) e "10,50" (deve ACEITAR!).
 * 3. Peça a quantidade em estoque (int >= 0).
 * 4. Imprima o resumo do produto cadastrado com o valor total em estoque (preco * estoque).
 */
using System;
using System.Globalization;

public static class Ex02
{
    public static void Executar()
    {
        string nome;
        decimal preco;
        int estoque;
        var culturaPtBr = new CultureInfo("pt-BR");

        
        while (true)
        {
            Console.Write("Digite o nome do Produto: ");
            nome = Console.ReadLine() ?? "";

            if (!string.IsNullOrWhiteSpace(nome))
            {
                break; 
            }

            Console.WriteLine("INVÁLIDO! Tente novamente.");
        }

       
        while (true)
        {
            Console.Write("Digite o Preço do Produto: ");
            string? entrada = Console.ReadLine();

            if (decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint, culturaPtBr, out preco) && preco > 0)
            {
                break; 
            }

            Console.WriteLine("PREÇO INVALIDO! Digite um valor maior que zero.");
        }

        
    

        while (true)
            {
                Console.Write("Digite agora a quantidade do Produto: ");

                if (int.TryParse(Console.ReadLine(), out estoque) && estoque >= 0)
                {
                    break; 
                }

                Console.WriteLine("Quantidade inválida! Digite 0 ou maior.");
            }

            
            decimal totalEstoque = preco * estoque;
            Console.WriteLine($"Produto: {nome} | Preço: {preco.ToString("C", culturaPtBr)} | Estoque: {estoque} | Total em estoque: {totalEstoque.ToString("C", culturaPtBr)}");
    }
}
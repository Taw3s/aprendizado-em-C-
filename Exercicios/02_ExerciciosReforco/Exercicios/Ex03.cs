namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 03 — Decisões (if/else + switch expression com tupla)
 *
 * O QUE FAZER:
 * 1. Peça o valor da compra (decimal > 0).
 * 2. Peça a região de entrega (1 - Sul, 2 - Sudeste, 3 - Nordeste, 4 - Outros).
 * 3. Use UM ÚNICO switch expression retornando tupla (string regiao, decimal frete):
 *    - 1 => ("Sul", 25m)
 *    - 2 => ("Sudeste", 15m)
 *    - 3 => ("Nordeste", 35m)
 *    - 4 => ("Outros", 50m)
 * 4. Regra de frete grátis (if): se valorCompra >= 300m, o frete vira 0m!
 * 5. Mostre: Região, Frete (ou "GRÁTIS" se 0) e Total a pagar.
 */
using System.Globalization;




public static class Ex03
{
    public static void Executar()
    {
        var culturaPtBr = new CultureInfo("pt-BR");

        decimal valor;
        while (true)
        {
            Console.Write("Digite o valor da compra: ");
            string? entrada = Console.ReadLine();

            if (decimal.TryParse(entrada, NumberStyles.AllowDecimalPoint, culturaPtBr, out valor) && valor > 0)
            {
                break;
            }

            Console.WriteLine("Valor inválido! Digite um número maior que zero.");
        }

        int opcao;
        Console.WriteLine("Digite a região da compra(1 - Sul , 2 - Sudeste 3 - Nordeste 4 - Outras):");
        while (!int.TryParse(Console.ReadLine(), out opcao) || opcao < 1 || opcao > 4)
        {
            Console.WriteLine("Região inválida");
        }

        (string nome, decimal frete) = opcao switch
        {
            1 => ("Sul", 25m),
            2 => ("Sudeste", 15m),
            3 => ("Nordeste", 35m),
            4 => ("Outros", 50m),
            _ => ("Outros", 50m)
        };

        if (valor >= 300m)
        {
            frete = 0m;
        }

        decimal total = valor + frete;
        string textoFrete = frete == 0m ? "GRÁTIS" : frete.ToString("C", culturaPtBr);

        Console.WriteLine($"Região: {nome} | Frete: {textoFrete} | TOTAL A PAGAR: {total.ToString("C", culturaPtBr)}");
    }
}



namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 01 — Variáveis, decimal e Formatação (Calculadora de Gorjeta)
 *
 * O QUE FAZER:
 * 1. Pergunte o valor da conta do restaurante (decimal).
 * 2. Pergunte a porcentagem de gorjeta (ex: 10 para 10%) (decimal).
 * 3. Pergunte em quantas pessoas a conta será dividida (int).
 * 4. Calcule:
 *    - valorGorjeta = conta * (porcentagem / 100m)
 *    - totalComGorjeta = conta + valorGorjeta
 *    - valorPorPessoa = totalComGorjeta / pessoas
 * 5. Mostre tudo formatado com :C (ex: "Gorjeta: R$ 20,00 | Total: R$ 220,00 | Por pessoa: R$ 55,00").
 *
 * REGRA: valide com TryParse para não quebrar se digitar errado (se inválido ou <= 0, avise e dê return;).
 */
public static class Ex01
{
    public static void Executar()
    {
        Console.Write("Qual o valor da conta do restaurante?! ");
        decimal valor;
        while (!decimal.TryParse(Console.ReadLine(), out valor) || valor <= 0)
        {
            Console.WriteLine("Valor Invalido");
        }

        Console.Write("Qual a porcentagem da gorjeta? ");
        decimal gorjeta;
        while (!decimal.TryParse(Console.ReadLine(), out gorjeta) || gorjeta <= 0)
        {
            Console.WriteLine("Valor da gorjeta Invalido");
        }

        Console.Write("Qual a quantidade de Pessoas? ");
        int quantidade;
        while (!int.TryParse(Console.ReadLine(), out quantidade) || quantidade <= 0)
        {
            Console.WriteLine("Número de pessoas Invalido");
        }

        decimal gorjetaCalculada = ValorGorjeta(valor, gorjeta);
        decimal total = TotalComGorjeta(valor, gorjeta);
        decimal porPessoa = ValorPorPessoa(total, quantidade);

        Console.WriteLine($"Gorjeta: {gorjetaCalculada:C} | Total: {total:C} | Por pessoa: {porPessoa:C}");
    }

    private static decimal ValorGorjeta(decimal valor, decimal gorjeta)
    {
        return valor * (gorjeta / 100m);
    }

    private static decimal TotalComGorjeta(decimal valor, decimal gorjeta)
    {
        return valor + ValorGorjeta(valor, gorjeta);
    }

    private static decimal ValorPorPessoa(decimal totalComGorjeta, int pessoas)
    {
        return totalComGorjeta / pessoas;
    }
}

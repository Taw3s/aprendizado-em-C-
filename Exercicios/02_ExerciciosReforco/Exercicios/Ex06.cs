namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 06 — Métodos (Funções + Parâmetros + Retorno + void)
 *
 * O QUE FAZER:
 * Crie 4 métodos privados/estáticos dentro desta classe Ex06:
 * 1. private static double LerDouble(string mensagem)
 *    -> valida com while + double.TryParse e retorna o número.
 * 2. private static double CelsiusParaFahrenheit(double celsius)
 *    -> fórmula: (celsius * 9.0 / 5.0) + 32.0
 * 3. private static double KmParaMilhas(double km)
 *    -> fórmula: km * 0.621371
 * 4. private static void ExibirResultado(string titulo, double valorFinal, string unidade)
 *    -> imprime formatado com 2 casas decimais, ex: "Temperatura: 86,00 °F".
 *
 * No Executar(): faça um menu simples (1 - °C -> °F, 2 - km -> milhas, 3 - Voltar) chamando seus 4 métodos!
 */
public static class Ex06
{
    public static void Executar()
    {
        while (true)
        {
            Console.WriteLine("\n--- CONVERSOR DE MEDIDAS ---");
            Console.WriteLine("1 - °C -> °F");
            Console.WriteLine("2 - km -> milhas");
            Console.WriteLine("3 - Voltar");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out int opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    double celsius = LerDouble("Digite a temperatura em °C: ");
                    double fahrenheit = CelsiusParaFahrenheit(celsius);
                    ExibirResultado("Temperatura", fahrenheit, "°F");
                    break;

                case 2:
                    double km = LerDouble("Digite a distância em km: ");
                    double milhas = KmParaMilhas(km);
                    ExibirResultado("Distância", milhas, "milhas");
                    break;

                case 3:
                    return;

                default:
                    Console.WriteLine("Opção inexistente!");
                    break;
            }
        }
    }



    private static double LerDouble(string mensagem)
    {
        while (true)
        {
            Console.Write(mensagem);
            // Removido o '!' — se a conversão DER CERTO, retorna o valor
            if (double.TryParse(Console.ReadLine(), out double valor))
            {
                return valor;
            }
            Console.WriteLine("Valor inválido! Digite um número válido.");
        }
    }

    private static double CelsiusParaFahrenheit(double celsius)
    {
        return (celsius * 9.0 / 5.0) + 32.0;
    }

    private static double KmParaMilhas(double km)
    {
        double milha = km * 0.621371; // Adicionado o ';'
        return milha;
    }

    private static void ExibirResultado(string titulo, double valorFinal, string unidade)
    {
        // O ':F2' formata o double com exatamente 2 casas decimais
        Console.WriteLine($"{titulo}: {valorFinal:F2} {unidade}");
    }
}
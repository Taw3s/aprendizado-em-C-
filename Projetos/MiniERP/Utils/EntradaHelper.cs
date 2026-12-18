using System.Globalization;

namespace MiniERP.Utils
{
    public static class EntradaHelper
    {
        public static string LerTextoObrigatorio(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? texto = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(texto))
                {
                    return texto.Trim();
                }

                Console.WriteLine("Campo obrigatório! Digite um texto válido.");
            }
        }

        public static int LerInteiro(string mensagem, int minimo = 0)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                if (int.TryParse(entrada, out int valor) && valor >= minimo)
                {
                    return valor;
                }

                Console.WriteLine($"Número inválido! Digite um inteiro maior ou igual a {minimo}.");
            }
        }

        public static decimal LerDecimalPositivo(string mensagem)
        {
            while (true)
            {
                Console.Write(mensagem);
                string? entrada = Console.ReadLine();

                bool valido = decimal.TryParse(
                    entrada,
                    NumberStyles.AllowDecimalPoint,
                    new CultureInfo("pt-BR"),
                    out decimal valor
                );

                if (valido && valor > 0)
                {
                    return valor;
                }

                Console.WriteLine("Valor inválido! Digite um preço maior que zero usando vírgula (ex: 19,90).");
            }
        }
    }
}

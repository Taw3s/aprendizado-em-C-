namespace SistemaBanco.Utils;

// Fase 1: crie aqui métodos estáticos (public static) para ler texto, decimal e int com validação!
// Dica: métodos 'static' podem ser chamados direto assim: EntradaHelper.LerTexto("Digite...");
public static class EntradaHelper
{
    public static string LerTextoObrigatorio(string mensagem)
    {
        while(true){
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Este campo é obrigatório. Tente novamente.");
                continue;

            }

            return entrada.Trim();
            
        }
    }

    public static decimal LerDecimalPositivo(string mensagem, bool permitirZero = false)
    {
       
        while (true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            
            if (!decimal.TryParse(entrada, out decimal valor))
            {
                Console.WriteLine("Valor inválido! Digite um número.");
                continue; // Volta para o início do while
            }

            // 2. Verifica se atende à regra de positivo / zero
            if (valor < 0 || (!permitirZero && valor == 0))
            {
                Console.WriteLine(permitirZero 
                    ? "O valor não pode ser negativo." 
                    : "O valor deve ser maior que zero.");
                continue;
            }

            // Se passou pelas duas validações, retorna o número
            return valor;
        }
    }

    public static int LerInteiro(string mensagem, int minimo = 1 , int maximo = int.MaxValue)
    {
        while(true)
        {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            if(!int.TryParse(entrada, out int valor))
            {
                Console.WriteLine("Valor inválido! Digite um número.");
                continue;  
            }

            if(valor < minimo || valor > maximo)
            {
                Console.WriteLine("Valor invalido!");
                continue;
        }

        return valor;
     
        }

    }

    public static string LerSenha(string mensagem)
    {
        while(true)
            {
            Console.Write(mensagem);
            string? entrada = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(entrada))
            {
                Console.WriteLine("Este campo é obrigatório. Tente novamente.");
                continue;
            }

            if(entrada.Length < 4)
            {
                Console.WriteLine("Senha muito curta!");
                continue;  
            }

            return entrada;
        
            }
    }
 
}

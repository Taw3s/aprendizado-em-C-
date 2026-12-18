namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 05 — List<T> e foreach (Lista de Compras — SEM LINQ!)
 *
 * O QUE FAZER:
 * Crie uma List<string> compras = []; e um menu em while (true):
 * 1 - Adicionar item (não aceitar vazio; usar .Add)
 * 2 - Listar itens (mostrar numerado: "1. Arroz", "2. Feijão" usando for ou contador)
 * 3 - Remover item pelo número da lista (lembre que índice começa em 0 -> RemoveAt(indice - 1)!)
 * 4 - Limpar lista (.Clear())
 * 5 - Voltar ao menu principal (return;)
 */
public static class Ex05
{
    public static void Executar()
    {
        List<string> compras = [];

        while (true)
        {
            Console.WriteLine("1 - Adicionar item");
            Console.WriteLine("2 - Listar itens");
            Console.WriteLine("3 - Remover item pelo número da lista");
            Console.WriteLine("4 - Limpar lista");
            Console.WriteLine("5 - Voltar ao menu principal");
            Console.Write("Escolha uma opção: ");


            if (!int.TryParse(Console.ReadLine(), out int opcao))
            {
                Console.WriteLine("Opção inválida!");
                continue;
            }

            switch (opcao)
            {
                case 1:
                    Console.Write("Nome do produto: ");
                    string nome = Console.ReadLine() ?? "";


                    if (string.IsNullOrWhiteSpace(nome))
                    {
                        Console.WriteLine("Nome inválido!");
                        break;
                    }

                    Console.Write("Preço do produto: ");
                    double valor;

                    while (!double.TryParse(Console.ReadLine(), out valor) || valor <= 0)
                    {
                        Console.Write("Valor inválido! Digite novamente: ");
                    }


                    string itemFormatado = $"{nome} | R$ {valor:F2}";
                    compras.Add(itemFormatado);
                    Console.WriteLine("Item adicionado!");
                    break;

                case 2:
                    if (compras.Count == 0)
                    {
                        Console.WriteLine("A lista está vazia.");
                        break;
                    }

                    int contador = 1;
                    foreach (var item in compras)
                    {

                        Console.WriteLine($"{contador}. {item}");
                        contador++;
                    }
                    break;


                case 3:
                    if (compras.Count == 0)
                    {
                        Console.WriteLine("A lista está vazia!");
                        break;
                    }

                    Console.Write($"Digite o número do item para remover (1 a {compras.Count}): ");
                    if (!int.TryParse(Console.ReadLine(), out int numero) || numero < 1 || numero > compras.Count)
                    {
                        Console.WriteLine("Número inválido!");
                        break;
                    }

                    string removido = compras[numero - 1]; // guarda só pra avisar qual saiu
                    compras.RemoveAt(numero - 1);
                    Console.WriteLine($"Item '{removido}' removido!");
                    break;

                case 4:
                    Console.Write("Limpando!");
                    compras.Clear();
                    break;
                case 5:
                    return;
            }
        }
    }
}


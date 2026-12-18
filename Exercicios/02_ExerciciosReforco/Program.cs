using ExerciciosReforco.Exercicios;

while (true)
{
    Console.WriteLine("\n=== DOJO C# — 10 EXERCÍCIOS DE REFORÇO ===");
    Console.WriteLine(" 1 - Variáveis, decimal e formatação (Gorjeta)");
    Console.WriteLine(" 2 - Validação blindada (while + TryParse + pt-BR)");
    Console.WriteLine(" 3 - Decisões (if/else + switch com tupla)");
    Console.WriteLine(" 4 - Loops (Jogo de Adivinhação)");
    Console.WriteLine(" 5 - List<T> e foreach (Carrinho sem LINQ)");
    Console.WriteLine(" 6 - Métodos (Conversor com 4 funções)");
    Console.WriteLine(" 7 - POO 1 (Classe Carro + private set)");
    Console.WriteLine(" 8 - POO 2 (Batalha RPG entre 2 objetos)");
    Console.WriteLine(" 9 - LINQ puro (6 consultas em lista de Filmes)");
    Console.WriteLine("10 - JSON + try/catch (Mini Bloco de Notas)");
    Console.WriteLine(" 0 - Sair");
    Console.Write("\nEscolha o exercício (0 a 10): ");

    if (!int.TryParse(Console.ReadLine(), out int escolha) || escolha < 0 || escolha > 10)
    {
        Console.WriteLine("Opção inválida!");
        continue;
    }

    if (escolha == 0)
    {
        Console.WriteLine("Bons estudos! Até a próxima!");
        return;
    }

    Console.WriteLine($"\n--- EXECUTANDO EXERCÍCIO {escolha:D2} ---");
    switch (escolha)
    {
        case 1: Ex01.Executar(); break;
        case 2: Ex02.Executar(); break;
        case 3: Ex03.Executar(); break;
        case 4: Ex04.Executar(); break;
        case 5: Ex05.Executar(); break;
        case 6: Ex06.Executar(); break;
        case 7: Ex07.Executar(); break;
        case 8: Ex08.Executar(); break;
        case 9: Ex09.Executar(); break;
        case 10: Ex10.Executar(); break;
    }
}

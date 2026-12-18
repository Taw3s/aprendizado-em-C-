
/*
 * EXERCÍCIO 10 — JSON + try/catch (Mini Bloco de Notas Persistente!)
 *
 * O QUE FAZER:
 * 1. Crie a classe 'Nota' aqui embaixo:
 *    - public int Id { get; set; }
 *    - public string Texto { get; set; } = "";
 *    - public DateTime Data { get; set; } = DateTime.Now;
 * 2. Implemente SalvarNotas(string caminho, List<Nota> lista) e CarregarNotas(string caminho)
 *    usando System.Text.Json + File.Exists + try / catch.
 * 3. No Executar():
 *    - Carregue de "notas.json"
 *    - Menu em while (true):
 *      1 - Nova nota (gera Id automático com Max + 1, adiciona e SALVA)
 *      2 - Listar notas
 *      3 - Apagar nota por Id (FirstOrDefault + Remove + SALVA)
 *      4 - Voltar (return;)
 */
using System.Text.Json;

namespace ExerciciosReforco.Exercicios;

public class Nota
{
    public int Id { get; set; }
    public string Texto { get; set; } = "";
    public DateTime Data { get; set; } = DateTime.Now;
}

public static class Ex10
{
    static string caminho = "notas.json";
    static List<Nota> notas = CarregarNotas(caminho);

    public static void Executar()
    {
        while (true)
        {
            Console.WriteLine("\n====Notas===");
            Console.WriteLine("1 - Nova nota");
            Console.WriteLine("2 - Listar notas");
            Console.WriteLine("3 - Apagar nota");
            Console.WriteLine("4 - Voltar");
            Console.Write("Digite a opção:");

            int opcao;
            while (!int.TryParse(Console.ReadLine(), out opcao) || opcao <= 0)
            {
                Console.Write("Invalido");
                return;
            }

            switch (opcao)
            {
                case 1:
                    int novoId = notas.Count == 0 ? 1 : notas.Max(n => n.Id) + 1;

                    Console.Write("Digite sua nota: ");
                    string texto = Console.ReadLine()?.Trim() ?? "";

                    Nota novaNota = new Nota
                    {
                        Id = novoId,
                        Texto = texto
                    };

                    notas.Add(novaNota);

                    SalvarNotas(caminho, notas);
                    break;

                case 2:

                    if (notas.Count == 0)
                    {
                        Console.WriteLine("Nenhuma nota cadastrada");
                        break;
                    }

                    foreach (Nota n in notas)
                    {
                        Console.WriteLine($"[{n.Data:dd/MM/yyyy}] {n.Id} {n.Texto}");

                    }
                    break;

                case 3:
                    Console.Write("Digite o Id da nota para apagar: ");
                    if (!int.TryParse(Console.ReadLine(), out int idRemover))
                    {
                        Console.WriteLine("Id inválido!");
                        break;
                    }

                    Nota? alvo = notas.FirstOrDefault(n => n.Id == idRemover);
                    if (alvo == null)
                    {
                        Console.WriteLine("Nota não encontrada!");
                    }
                    else
                    {
                        notas.Remove(alvo);
                        SalvarNotas(caminho, notas);
                        Console.WriteLine("Nota apagada com sucesso!");
                    }
                    break;


                case 4:
                    return;
            }
        }
    }

    public static void SalvarNotas(string caminho, List<Nota> lista)
    {
        var opcoes = new JsonSerializerOptions { WriteIndented = true };

        string json = JsonSerializer.Serialize(lista, opcoes);

        File.WriteAllText(caminho, json);
    }

    public static List<Nota> CarregarNotas(string caminho)
    {
        if (!File.Exists(caminho)) return [];

        try
        {
            string json = File.ReadAllText(caminho);

            return JsonSerializer.Deserialize<List<Nota>>(json) ?? [];
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erro ao ler arquivo: {ex.Message}");
            return [];
        }
    }
}

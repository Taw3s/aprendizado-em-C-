using System.Text.Json;

namespace ExerciciosReforco.Exercicios;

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
public static class Ex10
{
    public static void Executar()
    {
        Console.WriteLine("Ex10 ainda não implementado!");
    }
}

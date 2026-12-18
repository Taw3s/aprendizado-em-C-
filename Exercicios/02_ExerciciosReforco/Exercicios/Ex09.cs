namespace ExerciciosReforco.Exercicios;

/*
 * EXERCÍCIO 09 — LINQ Puro (6 Consultas Rápidas em Lista de Filmes!)
 *
 * O QUE FAZER (SEM usar foreach para filtrar/somar/buscar — só LINQ!):
 * 1. Quantos filmes são do gênero "Ficção"?                      -> .Count(f => ...)
 * 2. Qual a média de nota de TODOS os filmes?                     -> .Average(f => ...)
 * 3. Liste apenas os filmes com Nota >= 8.5                       -> .Where(f => ...)
 * 4. Encontre o primeiro filme lançado depois de 2015             -> .FirstOrDefault(f => ...)
 * 5. Mostre o TOP 3 filmes com maior nota                         -> .OrderByDescending(...).Take(3)
 * 6. Agrupe por Gênero e mostre a nota média de cada gênero!      -> .GroupBy(f => f.Genero)
 */
public static class Ex09
{
    public static void Executar()
    {
        List<Filme> filmes =
        [
            new Filme("Interestelar",       "Ficção",   8.7, 2014),
            new Filme("Matrix",             "Ficção",   8.7, 1999),
            new Filme("Duna",               "Ficção",   8.0, 2021),
            new Filme("O Poderoso Chefão",  "Drama",    9.2, 1972),
            new Filme("Clube da Luta",      "Drama",    8.8, 1999),
            new Filme("Parasita",           "Drama",    8.5, 2019),
            new Filme("Vingadores: Ultimato","Ação",    8.4, 2019),
            new Filme("Mad Max: Estrada...", "Ação",    8.1, 2015)
        ];

        Console.WriteLine($"Total de filmes na base: {filmes.Count}");
        Console.WriteLine("Agora implemente as 6 consultas LINQ abaixo!");

        // 1. Count (Ficção)

        int qtdFiccao = filmes.Count(f => f.Genero == "Ficção");
        Console.WriteLine($"Filmes de Ficção: {qtdFiccao}");
        // 2. Average (média geral)


        double media = filmes.Average(f => f.Nota);
        Console.WriteLine($"Média geral: {media:F2}");

        // 3. Where (Nota >= 8.5)

        var melhores = filmes.Where(f => f.Nota >= 8.5);
        foreach (var f in melhores)
            Console.WriteLine($"- {f.Titulo} ({f.Nota})");
        // 4. FirstOrDefault (Ano > 2015)

        var recente = filmes.FirstOrDefault(f => f.Ano > 2015);
        if (recente != null)
            Console.WriteLine($"1º após 2015: {recente.Titulo} ({recente.Ano})");
        // 5. OrderByDescending + Take(3)


        var top3 = filmes.OrderByDescending(f => f.Nota).Take(3);
        foreach (var f in top3)
            Console.WriteLine($"TOP: {f.Titulo} - {f.Nota}");
        // 6. GroupBy (nota média por gênero)

        var porGenero = filmes.GroupBy(f => f.Genero);
        foreach (var grupo in porGenero)
        {
            Console.WriteLine($"{grupo.Key}: média {grupo.Average(f => f.Nota):F2}");
        }

    }
}

public class Filme
{
    public string Titulo { get; }
    public string Genero { get; }
    public double Nota { get; }
    public int Ano { get; }

    public Filme(string titulo, string genero, double nota, int ano)
    {
        Titulo = titulo;
        Genero = genero;
        Nota = nota;
        Ano = ano;
    }
}

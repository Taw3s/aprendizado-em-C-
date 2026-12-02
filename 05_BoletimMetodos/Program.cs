string nome = LerNome("Nome do aluno: ");

List<double> notas = [];
for (int i = 1; i <= 3; i++)
{
    double nota = LerNota($"Digite a nota {i}: ");
    notas.Add(nota);
}

double media = CalcularMedia(notas);
string situacao = VerificarSituacao(media);
ExibirBoletim(nome, notas, media, situacao);

string LerNome(string mensagem)
{
    while (true)
    {
        Console.Write(mensagem);
        string texto = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(texto))
        {
            return texto.Trim();
        }

        Console.WriteLine("Entrada inválida. Tente novamente.");
    }
}

double LerNota(string mensagem)
{
    while (true) {
        Console.Write(mensagem);
        if (double.TryParse(Console.ReadLine(), out double nota) && nota >= 0 && nota <= 10)
        {
            return nota;
        }
        Console.WriteLine("Nota inválida! Digite um número entre 0 e 10.");

    }
}

double CalcularMedia(List<double> notas)
{
    double soma = 0;
    foreach (double nota in notas)
    {
    soma += nota;
    }
    return soma / notas.Count;
}
string VerificarSituacao(double media)
{
    if (media >= 7) return "Aprovado";
    if (media >= 5) return "Recuperação";
    
    return "Reprovado";
}


void ExibirBoletim(string nome, List<double> notas, double media, string situacao)
{
    Console.WriteLine("\n=== BOLETIM ===");
    Console.WriteLine($"Aluno: {nome}");
    Console.WriteLine("Notas:");
    foreach (double nota in notas)
    {
        Console.WriteLine($"- {nota:F1}");
    }
    Console.WriteLine($"Média: {media:F1}");
    Console.WriteLine($"Situação: {situacao}");
}
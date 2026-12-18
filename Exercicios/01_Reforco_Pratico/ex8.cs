using System;
using System.Collections.Generic;
using System.Linq;

var chamados = new List<Chamado>
{
    new Chamado { Codigo = "101", Titulo = "Servidor fora do ar", Prioridade = "Prioridade 1", Responsavel = "Ana" },
    new Chamado { Codigo = "102", Titulo = "Trocar mouse", Prioridade = "Prioridade 3", Responsavel = "Bruno" },
    new Chamado { Codigo = "103", Titulo = "Erro no pagamento", Prioridade = "Prioridade 1", Responsavel = null },
    new Chamado { Codigo = "104", Titulo = "Atualizar relatorio", Prioridade = "Prioridade 2", Responsavel = "Clara" }
};

var primeiroChamado = chamados.FirstOrDefault(c => c.Prioridade == "Prioridade 1");
Console.WriteLine(primeiroChamado?.Prioridade ?? "Chamados de prioridade 1 não encontrados");


var chamadosPrioridade1 = chamados.Where(c => c.Prioridade == "Prioridade 1");
foreach (var c in chamadosPrioridade1)
{
    Console.WriteLine($"Título: {c.Titulo} - Responsável: {c.Responsavel ?? "Sem responsável"}");
}

Console.WriteLine("\nDigite o código do chamado:");
string? codigoDigitado = Console.ReadLine();

if (int.TryParse(codigoDigitado, out _))
{
    var chamadoEncontrado = chamados.FirstOrDefault(c => c.Codigo == codigoDigitado);

    if (chamadoEncontrado != null)
        Console.WriteLine($"Título: {chamadoEncontrado.Titulo}");
    else
        Console.WriteLine("Chamado não encontrado na lista.");
}
else
{
    Console.WriteLine("Código inválido (digite apenas números).");
}


Console.WriteLine("\nDigite um número de prioridade (1, 2 ou 3):");
string? prioridade = Console.ReadLine();

string escolha = prioridade switch
{
    "1" => "Alta",
    "2" => "Média",
    "3" => "Baixa",
    _ => "Prioridade Desconhecida"
};

Console.WriteLine($"Prioridade selecionada: {escolha}");

class Chamado
{
    public string Codigo { get; set; } = "";
    public string Titulo { get; set; } = "";
    public string Prioridade { get; set; } = "";
    public string? Responsavel { get; set; } = "";
}

using System;
using System.Collections.Generic;
using System.Linq;

var livros = new List<Livro>
{
    new Livro { Nome = "Dom Casmurro", Emprestado = "Ana" },
    new Livro { Nome = "O Hobbit", Emprestado = null },
    new Livro { Nome = "1984", Emprestado = "Carlos" }
};

foreach (var livro in livros)
{
    string pessoa = livro.Emprestado ?? "Disponível";
    Console.WriteLine($"{livro.Nome} - emprestado para: {pessoa}");
}

class Livro
{
    public string Nome { get; set; }
    public string? Emprestado { get; set; }
}

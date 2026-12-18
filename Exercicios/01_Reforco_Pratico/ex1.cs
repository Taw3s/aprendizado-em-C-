using System;
using System.Collections.Generic;
using System.Linq;


var produtos = new List<Produtos>
{
    new Produtos { Nome = "Caderno", Preco = 25.00m },
    new Produtos { Nome = "Mochila", Preco = 120.00m },
    new Produtos { Nome = "Caneta", Preco = 5.50m },
    new Produtos { Nome = "Fone de Ouvido", Preco = 89.90m }
};

var maiores = produtos.Where(p => p.Preco > 50);

foreach (var p in maiores)
{
    Console.WriteLine($"Nome: {p.Nome} | Preco: {p.cPreco}");
}

class Produtos
{
    public string Nome { get; set; }
    public decimal Preco { get; set; }
}

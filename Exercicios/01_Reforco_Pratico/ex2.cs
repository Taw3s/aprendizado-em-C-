using System;
using System.Collections.Generic;
using System.Linq;


var funcionarios = new List<Funcionario>
{
    new Funcionario { Nome = "Ana", Salario = 2000.00m },
    new Funcionario { Nome = "Bruno", Salario = 3850.00m },
    new Funcionario { Nome = "Carla", Salario = 5000.00m }
};

var colecao = funcionarios.Select(f => f.Salario * 1.10m);

foreach (var c in colecao)
{
    Console.WriteLine($"Salario: {c}");
}

class Funcionario
{
    public string Nome { get; set; }
    public decimal Salario { get; set; }
}
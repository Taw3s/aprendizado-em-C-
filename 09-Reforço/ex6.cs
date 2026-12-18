using System;
using System.Collections.Generic;
using System.Linq;

Console.WriteLine("Digite qualquer coisa:");
string coisa = Console.ReadLine();

bool valida = int.TryParse(coisa, out _);

if (valida)
{
    Console.WriteLine($"Número: {coisa}");
}
else
{
    Console.WriteLine("Invalido");
}
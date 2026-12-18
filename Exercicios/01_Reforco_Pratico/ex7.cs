using System;
using System.Collections.Generic;
using System.Linq;


Console.WriteLine("Digite uma letra de conceito:");
string conceito = Console.ReadLine();

string escolha = conceito switch
{
    "A" => "Excelente",
    "B" => "Bom",
    "C" => "Regular",
    _ => "Conceito invalido!"
};

Console.WriteLine(escolha);
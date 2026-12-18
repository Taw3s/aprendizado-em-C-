using System;
using System.Collections.Generic;
using System.Linq;

var voos = new List<Voo>
{
    new Voo { Numero = "LA300" , Portao = "Portão: B12"},
    new Voo { Numero = "G3105" , Portao = "Portão: A04"},
    new Voo { Numero = "AD450" , Portao = "Portão: C08"}
};
Console.WriteLine("Digite o Número do Voo:");
string numero = Console.ReadLine();

var vooEncontrado = voos.FirstOrDefault(v =>
    v.Numero == numero);


Console.WriteLine(vooEncontrado?.Portao ?? "Voo não encontrado");
class Voo
{
    public string Numero { get; set; }
    public string Portao { get; set; }
}
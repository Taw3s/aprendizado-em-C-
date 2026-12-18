using System;
using System.Collections.Generic;
using System.Linq;

var contatos = new List<Contato>
{
    new Contato { Nome = "Lucas" , Telefone = "9999-1111"},
    new Contato { Nome = "Marina", Telefone = "9888-2222"},
    new Contato { Nome = "Pedro", Telefone = "9777-3333"}
};
Console.WriteLine("Digite o nome");
string procurador = Console.ReadLine();


var procurar = contatos.FirstOrDefault(c => c.Nome == procurador);

if (procurar != null)
{
    Console.WriteLine($"Telefone: {procurar.Telefone}");
}
else
{
    Console.WriteLine("Contato não encontrado!");
}

class Contato
{
    public string Nome { get; set; }
    public string Telefone { get; set; }
}
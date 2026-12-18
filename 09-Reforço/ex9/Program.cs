using Consecionaria;

var carro = new List<Carro>
{
    new Carro { Modelo = "Gol" , Ano = 2018 },
    new Carro { Modelo = "Onix" , Ano = 2021},
    new Carro { Modelo = "Civic", Ano = 2023}
};

var filtro = carro.Where(c => c.Ano >= 2020);

foreach (var c in filtro)
{
    Console.WriteLine($"\n Carro {c.Modelo} -- {c.Ano}");
}
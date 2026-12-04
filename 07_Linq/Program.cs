using Aula07Linq.Models;

// Base de dados fictícia de vendas para praticar LINQ (análise de dados em C#!)
List<Venda> vendas =
[
    new Venda("Notebook Pro",    "Eletrônicos", 4500m, 1, "São Paulo"),
    new Venda("Mouse Gamer",     "Periféricos",  180m, 3, "Curitiba"),
    new Venda("Teclado Mecânico","Periféricos",  350m, 2, "São Paulo"),
    new Venda("Monitor 27\"",    "Eletrônicos", 1600m, 1, "Rio de Janeiro"),
    new Venda("Headset USB",     "Periféricos",  250m, 4, "Belo Horizonte"),
    new Venda("Cadeira Ergon.",  "Móveis",      1200m, 1, "São Paulo"),
    new Venda("Webcam HD",       "Periféricos",  220m, 2, "Curitiba"),
    new Venda("Mesa Escritório", "Móveis",       950m, 2, "Rio de Janeiro"),
    new Venda("SSD 1TB",         "Eletrônicos",  420m, 3, "São Paulo"),
    new Venda("Mousepad XL",     "Periféricos",   90m, 5, "Curitiba")
];

Console.WriteLine("=== AULA 07: DESAFIOS DE LINQ (ANÁLISE DE DADOS) ===\n");

// ------------------------------------------------------------------
// DESAFIO 1 (Sum): Calcule o faturamento total de TODAS as vendas
// Dica: vendas.Sum(v => ...)
// ------------------------------------------------------------------

decimal total = vendas.Sum(v => v.Total);
Console.WriteLine($"Faturamento total: {total:C}");


// ------------------------------------------------------------------
// DESAFIO 2 (Where): Filtre apenas as vendas da cidade "São Paulo"
// e imprima Produto + Total de cada uma usando foreach
// ------------------------------------------------------------------


var vendasSP = vendas.Where(v => v.Cidade == "São Paulo");
foreach (var v in vendasSP)
{
    Console.WriteLine($"{v.Produto} - {v.Total:C}");
}

// ------------------------------------------------------------------
// DESAFIO 3 (Count): Quantas vendas foram da categoria "Periféricos"?
// Dica: vendas.Count(v => ...)
// ------------------------------------------------------------------
var qtd = vendas.Count(v => v.Categoria == "Periféricos");
Console.WriteLine($"Quantidade de vendas de periféricos: {qtd}");


// ------------------------------------------------------------------
// DESAFIO 4 (OrderByDescending + Take): Mostre o TOP 3 vendas mais caras (pelo Total)
// Dica: vendas.OrderByDescending(v => ...).Take(3)
// ------------------------------------------------------------------


var TopVendas = vendas.OrderByDescending(v => v.Total).Take(3);
foreach (var v in TopVendas)
{
    Console.WriteLine($"{v.Produto} - {v.Total:C}");
}


// ------------------------------------------------------------------
// DESAFIO 5 (FirstOrDefault): Busque a primeira venda com Total acima de R$ 2.000
// Se achar, mostre o Produto e o Total; senão avise que não encontrou.
// ------------------------------------------------------------------


var PrimeiraVenda = vendas.FirstOrDefault(v => v.Total > 2000);
if (PrimeiraVenda != null)
{
    Console.WriteLine($"{PrimeiraVenda.Produto} - {PrimeiraVenda.Total:C}");
}
else
{
    Console.WriteLine("Nenhuma venda acima de R$ 2.000 encontrada.");
}


// ------------------------------------------------------------------
// DESAFIO 6 (Where + Sum encadeados): Qual foi o faturamento total
// SOMENTE da categoria "Eletrônicos"?
// ------------------------------------------------------------------

var faturamento = vendas.Where(v => v.Categoria == "Eletrônicos").Sum(v => v.Total);
Console.WriteLine($"Faturamento total de eletrônicos: {faturamento:C}");

// ------------------------------------------------------------------
// DESAFIO BÔNUS (GroupBy — igual ao GROUP BY do SQL!):
// Agrupe as vendas por Categoria e mostre o faturamento total de cada categoria!
// Dica:
// var porCategoria = vendas.GroupBy(v => v.Categoria);
// foreach (var grupo in porCategoria) { ... grupo.Key ... grupo.Sum(v => v.Total) ... }
// ------------------------------------------------------------------

var porCategoria = vendas.GroupBy(v => v.Categoria);
foreach(var grupo in porCategoria)
{
   Console.WriteLine($"Categoria {grupo.Key}, com faturamento total de {grupo.Sum(v => v.Total):C}");
}
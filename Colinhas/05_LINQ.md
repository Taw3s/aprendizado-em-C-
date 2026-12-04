# Colinha 05 — LINQ & Expressões Lambda (`=>`)

O **LINQ** é praticamente **SQL escrito em C#** para consultar, filtrar, somar e agrupar qualquer `List<T>`.

---

## 1. Expressão Lambda (`=>`)
```csharp
// Python: lambda v: v.Cidade == "São Paulo"
// C#:     v => v.Cidade == "São Paulo"
```
Lê-se: *"para cada item `v` da lista, faça/verifique ..."*.

---

## 2. Métodos LINQ essenciais (com equivalente em SQL)

| LINQ em C# | Equivalente em SQL | O que devolve |
|---|---|---|
| `lista.Where(v => v.Total > 500)` | `WHERE total > 500` | Sequência filtrada *(use `.ToList()` se precisar de `List<T>`)* |
| `lista.FirstOrDefault(v => v.Id == 5)` | `WHERE id = 5 LIMIT 1` | 1º item encontrado ou `null` |
| `lista.Any(v => v.Total > 1000)` | `EXISTS (...)` | `bool` (`true` ou `false`) |
| `lista.Count(v => v.Cidade == "SP")` | `SELECT COUNT(*)` | `int` |
| `lista.Sum(v => v.Total)` | `SELECT SUM(total)` | Soma (`decimal`, `int`, `double`) |
| `lista.Average(v => v.Total)` | `SELECT AVG(total)` | Média |
| `lista.Max(v => v.Total)` / `.Min(...)` | `SELECT MAX/MIN` | Maior / menor valor |
| `lista.OrderBy(v => v.Total)` | `ORDER BY total ASC` | Ordenado crescente |
| `lista.OrderByDescending(v => v.Total)` | `ORDER BY total DESC` | Ordenado decrescente |
| `lista.Take(3)` | `LIMIT 3` | Pega os 3 primeiros |
| `lista.Select(v => v.Produto)` | `SELECT produto` | Transforma/escolhe só 1 campo |
| `lista.GroupBy(v => v.Categoria)` | `GROUP BY categoria` | Grupos (`grupo.Key` = nome do grupo) |

---

## 3. Encadeando LINQ (muito comum em Dados!)
```csharp
// Faturamento das vendas de Eletrônicos em São Paulo:
decimal total = vendas
    .Where(v => v.Categoria == "Eletrônicos" && v.Cidade == "São Paulo")
    .Sum(v => v.Total);

// Top 3 mais caras:
var top3 = vendas
    .OrderByDescending(v => v.Total)
    .Take(3);

// Agrupar por categoria (GROUP BY):
var porCategoria = vendas.GroupBy(v => v.Categoria);
foreach (var grupo in porCategoria)
{
    Console.WriteLine($"{grupo.Key}: {grupo.Sum(v => v.Total):C}");
}
```

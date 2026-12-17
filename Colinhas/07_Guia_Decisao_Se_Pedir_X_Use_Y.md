# Colinha 07 — Guia Rápido: "Se o exercício pedir X → Use Y"

Travou olhando pra tela branca? Ache aqui o que o enunciado pediu!

---

## 1. Tipos e Formatação
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Dinheiro / preço / saldo | `decimal` (com `m`) | `decimal preco = 19.90m;` |
| Número inteiro (idade, qtd, Id) | `int` | `int qtd = 5;` |
| Nota / medida com vírgula | `double` | `double nota = 8.5;` |
| Verdadeiro ou falso | `bool` | `bool ativo = true;` |
| Mostrar valor em Reais (`R$ 10,50`) | `{valor:C}` | `Console.WriteLine($"{total:C}");` |
| Mostrar com 2 casas decimais | `{valor:F2}` | `Console.WriteLine($"{media:F2}");` |
| Pegar data e hora de agora | `DateTime.Now` | `DateTime data = DateTime.Now;` |
| Sortear número aleatório (1 a 50) | `Random.Shared.Next(1, 51)` | `int n = Random.Shared.Next(1, 51);` |

---

## 2. Entrada de Dados e Validação
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Texto que não pode ficar vazio | `string.IsNullOrWhiteSpace` | `if (string.IsNullOrWhiteSpace(nome))` |
| Ler texto sem risco de `null` | `?.Trim() ?? ""` | `string s = Console.ReadLine()?.Trim() ?? "";` |
| Converter texto pra número sem quebrar | `TIPO.TryParse(..., out TIPO x)` | `int.TryParse(Console.ReadLine(), out int n)` |
| Insistir até o usuário digitar certo | `while (!TryParse(...) \|\| regra)` | `while (!int.TryParse(..., out n) \|\| n <= 0)` |
| Ler dinheiro pt-BR (barrar `10.50`!) | `NumberStyles.AllowDecimalPoint` + `CultureInfo("pt-BR")` | `decimal.TryParse(s, NumberStyles.AllowDecimalPoint, new CultureInfo("pt-BR"), out decimal v)` |
| Comparar texto ignorando MAIÚSCULAS | `Equals(..., OrdinalIgnoreCase)` | `nome.Equals("fim", StringComparison.OrdinalIgnoreCase)` |

---

## 3. Decisões e Repetições
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Escolher 1 entre várias opções de menu | `switch (opcao)` + `break;` | `case 1: ... break;` |
| Devolver 1 valor (ou 2 com tupla) por opção | `switch` expression | `(string nome, decimal frete) = op switch { 1 => ("Sul", 25m), _ => ... };` |
| `if / else` curtinho de 1 linha | Operador ternário `? :` | `string st = ok ? "[X]" : "[ ]";` |
| Menu que só fecha quando mandar | `while (true)` + `return;` / `break;` | `case 5: return;` |
| Pular pro início da próxima volta do loop | `continue;` | `if (invalido) continue;` |
| Repetir exatamente N vezes (ex: 1 a 7) | `for (int i = 1; i <= 7; i++)` | `for (int i = 1; i <= 3; i++)` |

---

## 4. Listas (`List<T>`) e LINQ *(nunca coloque `foreach` em volta de LINQ!)*
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Guardar vários itens dinamicamente | `List<Tipo> lista = [];` | `List<Produto> produtos = [];` |
| Adicionar / remover / limpar lista | `.Add()`, `.Remove()`, `.RemoveAt()`, `.Clear()` | `lista.Add(item);` |
| Ver se a lista está vazia | `lista.Count == 0` | `if (lista.Count == 0) break;` |
| **Gerar Id automático (1, 2, 3...)** | `.Count == 0 ? 1 : .Max(...) + 1` | `int id = lista.Count == 0 ? 1 : lista.Max(x => x.Id) + 1;` |
| **Buscar 1 item** (por Id, número, etc.) | `.FirstOrDefault(x => ...)` | `var p = produtos.FirstOrDefault(p => p.Id == id);` |
| **Filtrar vários itens** | `.Where(x => ...).ToList()` | `var caros = produtos.Where(p => p.Preco > 100m).ToList();` |
| **Somar** uma coluna | `.Sum(x => ...)` | `decimal total = vendas.Sum(v => v.Total);` |
| **Média** de uma coluna | `.Average(x => ...)` | `double media = filmes.Average(f => f.Nota);` |
| **Contar** quantos batem numa regra | `.Count(x => ...)` | `int qtd = tarefas.Count(t => t.Concluida);` |
| **Verificar se existe pelo menos 1** | `.Any(x => ...)` | `bool tem = produtos.Any(p => p.Estoque == 0);` |
| **Top N maiores** (ranking!) | `.OrderByDescending(x => ...).Take(3)` | `var top3 = filmes.OrderByDescending(f => f.Nota).Take(3);` |
| **Agrupar por categoria/gênero** | `.GroupBy(x => x.Categoria)` | `foreach (var g in vendas.GroupBy(v => v.Categoria))` → `g.Key` e `g.Sum(...)` |
| **Juntar listas de dentro de uma lista** | `.SelectMany(v => v.Itens)` | `var itens = vendas.SelectMany(v => v.Itens).ToList();` |

---

## 5. POO (Classes, Propriedades e Camadas)
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Criar vários objetos (`new Carro(...)`) | `public class` **(SEM `static`!)** | `public class Produto { ... }` |
| Caixa de ferramentas sem estado (`EntradaHelper`) | `public static class` | `EntradaHelper.LerInteiro(...)` |
| Dado que ninguém altera após criação | `{ get; }` | `public string Titular { get; }` |
| Dado que todos leem, mas só a classe altera | `{ get; private set; }` | `public decimal Saldo { get; private set; }` |
| Dado que precisa funcionar fácil com JSON | `{ get; set; }` | `public string Nome { get; set; } = "";` |
| Dado secreto interno (senha, lista interna) | `private` (com `_` na frente) | `private List<Transacao> _extrato = [];` |
| Impedir criar objeto com dado absurdo | `throw new ArgumentException(...)` | `if (saldo < 0) throw new ArgumentException(...);` |
| Usar classe que está em outra pasta | `using NomeProjeto.Pasta;` | `using MiniERP.Models;` |

---

## 6. Arquivos, JSON e CSV
| Se o exercício pedir... | Use... | Exemplo |
|---|---|---|
| Salvar lista em arquivo `.json` | `JsonSerializer.Serialize` + `File.WriteAllText` | `File.WriteAllText(caminho, JsonSerializer.Serialize(lista, opcoes));` |
| Carregar lista de arquivo `.json` | `File.Exists` + `try/catch` + `Deserialize` | `JsonSerializer.Deserialize<List<Nota>>(json) ?? []` |
| Criar pasta se ainda não existir | `Directory.CreateDirectory(...)` | `Directory.CreateDirectory("dados");` |
| Exportar tabela `.csv` pro Excel (pt-BR) | `StringBuilder` + `;` + `new UTF8Encoding(true)` | `File.WriteAllText("relatorio.csv", sb.ToString(), new UTF8Encoding(true));` |
